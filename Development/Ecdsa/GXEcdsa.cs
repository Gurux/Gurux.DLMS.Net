// --------------------------------------------------------------------------
// Gurux Ltd
//
// Copyright (c) Gurux Ltd.
//
// This file is part of Gurux Device Framework.
//
// Commit: $Format:%H$
// Date:   $Format:%cI$
//
// This software is available under either of the following licenses:
//
// 1. GNU General Public License, version 2 only (GPL-2.0-only).
//    See the LICENSE file included with this distribution.
//
// 2. A commercial license granted by Gurux Ltd under a separate written
//    agreement. Use under this option requires a valid commercial license
//    and is governed by the terms of that agreement.
//
// If you have not obtained a commercial license from Gurux Ltd,
// use of this software is governed by GPL-2.0-only.
//
// Commercial licensing: https://www.gurux.fi/
//
// SPDX-License-Identifier: GPL-2.0-only OR LicenseRef-Gurux-Commercial
// --------------------------------------------------------------------------
using Gurux.DLMS.Ecdsa.Enums;
using System;
using BigInteger = System.Numerics.BigInteger;
using System.Collections.Generic;
#if !WINDOWS_UWP
using System.Security.Cryptography;
#endif //!WINDOWS_UWP

namespace Gurux.DLMS.Ecdsa
{

    /// <summary>
    /// Signs and verifies ECDSA data and derives elliptic-curve shared secrets for P-256 and P-384.
    /// </summary>
    public class GXEcdsa
    {

        /// <summary>
        /// Public key.
        /// </summary>
        private GXPublicKey _publicKey;

        /// <summary>
        /// Private key.
        /// </summary>
        private readonly GXPrivateKey _privateKey;

        /// <summary>Curve parameters shared by operations on the configured key.</summary>
        private readonly GXCurve _curve;

        /// <summary>
        /// Gets the coordinate and scalar width of the selected elliptic curve in bytes.
        /// </summary>
        /// <param name="scheme">The elliptic curve scheme.</param>
        /// <returns>32 for P-256 or 48 for P-384.</returns>
        private static int SchemeSize(Ecc scheme)
        {
            return scheme == Ecc.P256 ? 32 : 48;
        }

#if NET5_0_OR_GREATER && !WINDOWS_UWP

        /// <summary>Maps a DLMS scheme to its platform curve.</summary>
        /// <param name="scheme">The DLMS elliptic curve scheme.</param>
        /// <returns>The corresponding named curve.</returns>
        internal static ECCurve NamedCurve(Ecc scheme)
        {
            return SchemeSize(scheme) == 32 ? ECCurve.NamedCurves.nistP256 : ECCurve.NamedCurves.nistP384;
        }

        /// <summary>Converts the public point to platform key parameters.</summary>
        /// <param name="key">The public key to convert.</param>
        /// <returns>The named curve and public point.</returns>
        private static ECParameters Parameters(GXPublicKey key)
        {
            return new ECParameters
            {
                Curve = NamedCurve(key.Scheme),
                Q = new ECPoint { X = key.X, Y = key.Y }
            };
        }

        /// <summary>Exports the private scalar with its public point.</summary>
        /// <returns>The parameters needed by the platform signing provider.</returns>
        private ECParameters PrivateParameters()
        {
            var parameters = Parameters(_privateKey.GetPublicKey());
            parameters.D = _privateKey.RawValue;
            return parameters;
        }
#endif

        /// <summary>
        /// Initializes signature verification using the supplied public key.
        /// </summary>
        /// <param name="key">Public key.</param>
        public GXEcdsa(GXPublicKey key) : this(key.Scheme)
        {
            _publicKey = key;
        }

        /// <summary>Initializes the curve parameters used by signing, verification, and key agreement.</summary>
        /// <param name="scheme">The curve used by the configured key.</param>
        private GXEcdsa(Ecc scheme)
        {
            _curve = new GXCurve(scheme);
        }

        /// <summary>
        /// Initializes signing and key agreement using the supplied private key.
        /// </summary>
        /// <param name="key">Private key.</param>
        public GXEcdsa(GXPrivateKey key) : this(key.Scheme)
        {
            _privateKey = key;
        }

#if !WINDOWS_UWP

        /// <summary>
        /// Hashes and signs data using the configured private key and the hash algorithm for its curve.
        /// </summary>
        /// <param name="data">Data to sign.</param>
        /// <returns>The fixed-width signature integers r and s concatenated in big-endian order.</returns>
        public byte[] Sign(byte[] data)
        {
            if (_privateKey == null)
            {
                throw new ArgumentException("Invalid private key.");
            }
            int width = SchemeSize(_privateKey.Scheme);
            byte[] digest = width == 32 ? GXHash.Sha256(data) : GXHash.Sha384(data);
#if NET5_0_OR_GREATER && !WINDOWS_UWP
            if (!OperatingSystem.IsBrowser())
            {
                using (var signer = ECDsa.Create(PrivateParameters()))
                    return signer.SignHash(digest, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
            }
#endif
            GXBigInteger pk = _privateKey.GetScalar(_curve);
            for (int attempt = 0; attempt < 128; ++attempt)
            {
                var nonce = GXPrivateKey.FromRawBytes(GetRandomNumber(_privateKey.Scheme));
                GXBigInteger r = new GXBigInteger(nonce.GetPublicKey().X);
                r.Mod(_curve.N);
                if (r.IsZero)
                {
                    continue;
                }
                GXBigInteger s = new GXBigInteger(pk);
                s.Multiply(r);
                s.Add(new GXBigInteger(digest));
                GXBigInteger inverse = nonce.GetScalar(_curve);
                inverse.Inv(_curve.N);
                s.Multiply(inverse);
                s.Mod(_curve.N);
                if (s.IsZero)
                {
                    continue;
                }
                byte[] signature = new byte[width * 2];
                Array.Copy(FixedWidth(r, width), signature, width);
                Array.Copy(FixedWidth(s, width), 0, signature, width, width);
                return signature;
            }
            throw new CryptographicException("Unable to generate a DLMS signature.");
        }

#endif //!WINDOWS_UWP

        /// <summary>
        /// Derives an ECDH shared secret using the configured private key and the peer public key.
        /// </summary>
        /// <param name="publicKey">Public key.</param>
        /// <returns>The big-endian x-coordinate of the shared curve point.</returns>
        public byte[] GenerateSecret(GXPublicKey publicKey)
        {
            if (_privateKey == null)
            {
                throw new ArgumentNullException("Invalid private key.");
            }
            if (_privateKey.Scheme != publicKey.Scheme)
            {
                throw new ArgumentNullException("Private key scheme is different than public key.");
            }
            Validate(publicKey);
#if NET8_0_OR_GREATER && !WINDOWS_UWP
            if (!OperatingSystem.IsBrowser())
            {
                using (var own = ECDiffieHellman.Create(PrivateParameters()))
                using (var peer = ECDiffieHellman.Create(Parameters(publicKey)))
                using (var peerKey = peer.PublicKey)
                    return own.DeriveRawSecretAgreement(peerKey);
            }
#endif
            GXBigInteger pk = _privateKey.GetScalar(_curve);

            GXByteBuffer bb = new GXByteBuffer();
            bb.Set(publicKey.RawValue);
            int size = SchemeSize(_privateKey.Scheme);
            GXBigInteger x = new GXBigInteger(bb.SubArray(1, size));
            GXBigInteger y = new GXBigInteger(bb.SubArray(1 + size, size));
            GXEccPoint p = new GXEccPoint(x, y);
            GXCurve curve = new GXCurve(_privateKey.Scheme);
            GXEccPoint ret = new GXEccPoint(null, null);
            GXShamirs.PointMulti(curve, ret, p, pk);
            return FixedWidth(ret.x, size);
        }

        /// <summary>
        /// Generate public and private key pair.
        /// </summary>
        /// <returns>Generated public and private keys.</returns>
        /// <param name="scheme">The elliptic curve scheme.</param>
        public static KeyValuePair<GXPublicKey, GXPrivateKey> GenerateKeyPair(Ecc scheme)
        {
#if NET5_0_OR_GREATER && !WINDOWS_UWP
            if (!OperatingSystem.IsBrowser())
            {
                using (var key = ECDsa.Create(NamedCurve(scheme)))
                {
                    var pair = key.ExportParameters(true);
                    var secret = GXPrivateKey.FromRawBytes(pair.D);
                    var raw = new GXByteBuffer();
                    raw.SetUInt8(4);
                    raw.Set(pair.Q.X);
                    raw.Set(pair.Q.Y);
                    return new KeyValuePair<GXPublicKey, GXPrivateKey>(GXPublicKey.FromRawBytes(raw.Array()), secret);
                }
            }
#endif
            GXPrivateKey pk = GXPrivateKey.FromRawBytes(GetRandomNumber(scheme));
            return new KeyValuePair<GXPublicKey, GXPrivateKey>(pk.GetPublicKey(), pk);
        }

        /// <summary>
        /// Verify that signature matches the data.
        /// </summary>
        /// <param name="signature">Generated signature.</param>
        /// <param name="data">The original data whose signature is being verified.</param>
        /// <returns>True if the signature is valid; otherwise, false.</returns>
        public bool Verify(byte[] signature, byte[] data)
        {
            Ecc scheme = _publicKey != null ? _publicKey.Scheme : _privateKey.Scheme;
            return VerifyHash(signature, scheme == Ecc.P256 ? GXHash.Sha256(data) : GXHash.Sha384(data));
        }

        /// <summary>Verify a fixed-width ECDSA signature against a SHA-256 or SHA-384 digest.</summary>
        /// <param name="signature">Concatenated fixed-width r and s integers.</param>
        /// <param name="hash">The caller-selected digest; longer digests are truncated to the subgroup bit length.</param>
        /// <returns>True if the signature is valid for the supplied hash; otherwise, false.</returns>
        public bool VerifyHash(byte[] signature, byte[] hash)
        {
            if (_publicKey == null)
            {
                if (_privateKey == null)
                {
                    throw new ArgumentNullException("Invalid private key.");
                }
                _publicKey = _privateKey.GetPublicKey();
            }
            if (hash == null || (hash.Length != 32 && hash.Length != 48) || signature == null || signature.Length != 2 * SchemeSize(_publicKey.Scheme))
            {
                return false;
            }
#if NET5_0_OR_GREATER && !WINDOWS_UWP
            if (!OperatingSystem.IsBrowser())
            {
                try
                {
                    using (var verifier = ECDsa.Create(Parameters(_publicKey)))
                        return verifier.VerifyHash(hash, signature, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
                }
                catch (CryptographicException) { return false; }
                catch (ArgumentException) { return false; }
            }
#endif
            return VerifyHashManaged(signature, hash);
        }

        /// <summary>Verifies signature and public-point bounds, then evaluates the ECDSA verification equation.</summary>
        /// <param name="signature">The fixed-width signature.</param>
        /// <param name="hash">The message digest.</param>
        /// <returns>True when the signature matches the public key and digest.</returns>
        private bool VerifyHashManaged(byte[] signature, byte[] hash)
        {
            if (_publicKey == null)
            {
                if (_privateKey == null)
                {
                    throw new ArgumentNullException("Invalid private key.");
                }
                _publicKey = _privateKey.GetPublicKey();
            }
            if (hash == null || (hash.Length != 32 && hash.Length != 48))
            {
                return false;
            }
            int size = SchemeSize(_publicKey.Scheme);
            if (signature == null || signature.Length != size * 2)
            {
                return false;
            }
            BigInteger n = Unsigned(_curve.N.ToArray(false));
            BigInteger p = Unsigned(_curve.P.ToArray(false));
            BigInteger a = Unsigned(_curve.A.ToArray(false));
            BigInteger b = Unsigned(_curve.B.ToArray(false));
            BigInteger r = Unsigned(signature, 0, size), s = Unsigned(signature, size, size);
            if (r <= 0 || s <= 0 || r >= n || s >= n)
            {
                return false;
            }
            var q = new VerificationPoint(Unsigned(_publicKey.X), Unsigned(_publicKey.Y));
            if (q.X < 0 || q.X >= p || q.Y < 0 || q.Y >= p || Mod(q.Y * q.Y - q.X * q.X * q.X - a * q.X - b, p) != 0)
            {
                return false;
            }
            // FIPS ECDSA uses the leftmost min(hash bits, subgroup bits) bits.
            BigInteger message = Unsigned(hash, 0, Math.Min(hash.Length, size));
            BigInteger w = BigInteger.ModPow(s, n - 2, n);
            var g = new VerificationPoint(Unsigned(_curve.G.x.ToArray(false)), Unsigned(_curve.G.y.ToArray(false)));
            var result = AddVerificationPoints(
                MultiplyVerificationPoint(g, message * w % n, p, a),
                MultiplyVerificationPoint(q, r * w % n, p, a), p, a);
            return result != null && result.X % n == r;
        }

        /// <summary>Stores an affine curve point used only for public signature verification.</summary>
        private sealed class VerificationPoint
        {

            /// <summary>Affine coordinates in the prime field.</summary>
            internal readonly BigInteger X, Y;

            /// <summary>Initializes the affine coordinates of a public verification point.</summary>
            /// <param name="x">The affine x-coordinate.</param>
            /// <param name="y">The affine y-coordinate.</param>
            internal VerificationPoint(BigInteger x, BigInteger y) { X = x; Y = y; }
        }

        /// <summary>Reads a big-endian byte array as a nonnegative integer.</summary>
        /// <param name="value">The big-endian bytes.</param>
        /// <returns>The unsigned integer.</returns>
        private static BigInteger Unsigned(byte[] value)
        {
            return Unsigned(value, 0, value.Length);
        }

        /// <summary>Reads a big-endian byte range as a nonnegative integer.</summary>
        /// <param name="value">The source bytes.</param>
        /// <param name="offset">The first byte to read.</param>
        /// <param name="count">The number of bytes to read.</param>
        /// <returns>The unsigned integer.</returns>
        private static BigInteger Unsigned(byte[] value, int offset, int count)
        {
            var littleEndian = new byte[count + 1];
            for (int i = 0; i < count; ++i)
            {
                littleEndian[i] = value[offset + count - 1 - i];
            }
            return new BigInteger(littleEndian);
        }

        /// <summary>Reduces an integer to the nonnegative residue modulo the field prime.</summary>
        /// <param name="value">The integer to reduce.</param>
        /// <param name="p">The field prime.</param>
        /// <returns>The nonnegative remainder.</returns>
        private static BigInteger Mod(BigInteger value, BigInteger p)
        {
            value %= p;
            return value.Sign < 0 ? value + p : value;
        }
        // Null represents the point at infinity. Handle equal/inverse points explicitly.

        /// <summary>Adds affine verification points; a null reference represents the point at infinity.</summary>
        /// <param name="left">The first point.</param>
        /// <param name="right">The second point.</param>
        /// <param name="p">The field prime.</param>
        /// <param name="a">The linear curve coefficient.</param>
        /// <returns>The resulting point, or null for the point at infinity.</returns>
        private static VerificationPoint AddVerificationPoints(VerificationPoint left, VerificationPoint right, BigInteger p, BigInteger a)
        {
            if (left == null)
            {
                return right;
            }
            if (right == null)
            {
                return left;
            }
            BigInteger numerator, denominator;
            if (left.X == right.X)
            {
                if (Mod(left.Y + right.Y, p) == 0)
                {
                    return null;
                }
                numerator = 3 * left.X * left.X + a;
                denominator = 2 * left.Y;
            }
            else { numerator = right.Y - left.Y; denominator = right.X - left.X; }
            BigInteger slope = Mod(numerator * BigInteger.ModPow(Mod(denominator, p), p - 2, p), p);
            BigInteger x = Mod(slope * slope - left.X - right.X, p);
            return new VerificationPoint(x, Mod(slope * (left.X - x) - left.Y, p));
        }

        /// <summary>Multiplies a public verification point by a scalar using variable-time projective arithmetic.</summary>
        /// <param name="point">The public point.</param>
        /// <param name="scalar">The verification multiplier.</param>
        /// <param name="p">The field prime.</param>
        /// <param name="a">The linear curve coefficient.</param>
        /// <returns>The resulting point, or null for the point at infinity.</returns>
        private static VerificationPoint MultiplyVerificationPoint(VerificationPoint point, BigInteger scalar, BigInteger p, BigInteger a)
        {
            if (point == null || scalar <= 0)
            {
                return null;
            }
            // Public verification only. Jacobian coordinates avoid an inversion
            // at every bit; do not reuse this variable-time code for private scalars.
            VerificationProjectivePoint result = null;
            BigInteger bit = BigInteger.One;
            while (bit <= scalar)
            {
                bit <<= 1;
            }
            for (bit >>= 1; bit > 0; bit >>= 1)
            {
                result = DoubleVerificationPoint(result, p, a);
                if ((scalar & bit) != 0)
                {
                    result = AddVerificationAffinePoint(result, point, p, a);
                }
            }
            if (result == null)
            {
                return null;
            }
            BigInteger inverse = BigInteger.ModPow(result.Z, p - 2, p);
            BigInteger square = Mod(inverse * inverse, p);
            return new VerificationPoint(Mod(result.X * square, p), Mod(result.Y * square * inverse, p));
        }
        // X/Z^2,Y/Z^3; null is infinity. All non-null Z values are nonzero mod p.

        /// <summary>Stores Jacobian verification coordinates, where the affine point is (X/Z squared, Y/Z cubed).</summary>
        private sealed class VerificationProjectivePoint
        {

            /// <summary>Projective coordinates of the verification point.</summary>
            internal readonly BigInteger X, Y, Z;

            /// <summary>Initializes the Jacobian coordinates of a public verification point.</summary>
            /// <param name="x">The projective X value.</param>
            /// <param name="y">The projective Y value.</param>
            /// <param name="z">The projective scale.</param>
            internal VerificationProjectivePoint(BigInteger x, BigInteger y, BigInteger z) { X = x; Y = y; Z = z; }
        }

        /// <summary>Doubles a Jacobian verification point; a null reference represents infinity.</summary>
        /// <param name="point">The point to double.</param>
        /// <param name="p">The field prime.</param>
        /// <param name="a">The linear curve coefficient.</param>
        /// <returns>The resulting point, or null for the point at infinity.</returns>
        private static VerificationProjectivePoint DoubleVerificationPoint(VerificationProjectivePoint point, BigInteger p, BigInteger a)
        {
            if (point == null || point.Y == 0)
            {
                return null;
            }
            BigInteger yy = Mod(point.Y * point.Y, p);
            BigInteger zz = Mod(point.Z * point.Z, p);
            BigInteger s = Mod(4 * point.X * yy, p);
            BigInteger m = Mod(3 * point.X * point.X + a * zz * zz, p);
            BigInteger x = Mod(m * m - 2 * s, p);
            return new VerificationProjectivePoint(x, Mod(m * (s - x) - 8 * yy * yy, p), Mod(2 * point.Y * point.Z, p));
        }

        /// <summary>Adds an affine verification point to a Jacobian point while preserving the infinity representation.</summary>
        /// <param name="left">The projective point.</param>
        /// <param name="right">The affine point.</param>
        /// <param name="p">The field prime.</param>
        /// <param name="a">The linear curve coefficient.</param>
        /// <returns>The resulting point, or null for the point at infinity.</returns>
        private static VerificationProjectivePoint AddVerificationAffinePoint(VerificationProjectivePoint left, VerificationPoint right, BigInteger p, BigInteger a)
        {
            if (left == null)
            {
                return right == null ? null : new VerificationProjectivePoint(right.X, right.Y, BigInteger.One);
            }
            if (right == null)
            {
                return left;
            }
            BigInteger zz = Mod(left.Z * left.Z, p);
            BigInteger h = Mod(right.X * zz - left.X, p);
            BigInteger r = Mod(right.Y * zz * left.Z - left.Y, p);
            if (h == 0)
            {
                return r == 0 ? DoubleVerificationPoint(left, p, a) : null;
            }
            BigInteger hh = Mod(h * h, p);
            BigInteger hhh = Mod(h * hh, p);
            BigInteger v = Mod(left.X * hh, p);
            BigInteger x = Mod(r * r - hhh - 2 * v, p);
            return new VerificationProjectivePoint(x, Mod(r * (v - x) - left.Y * hhh, p), Mod(left.Z * h, p));
        }

        /// <summary>
        /// Generate random number.
        /// </summary>
        /// <param name="scheme">The elliptic curve scheme.</param>
        /// <returns>Random number.</returns>
        private static byte[] GetRandomNumber(Ecc scheme)
        {
            var order = new GXCurve(scheme).N;
            byte[] bytes = new byte[SchemeSize(scheme)];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                for (int attempt = 0; attempt < 128; ++attempt)
                {
                    rng.GetBytes(bytes);
                    var candidate = new GXBigInteger(bytes);
                    if (!candidate.IsZero && candidate.Compare(order) < 0)
                    {
                        return bytes;
                    }
                }
            }
            throw new InvalidOperationException("Unable to sample a private scalar.");
        }

        /// <summary>Left-pads an unsigned integer with zero bytes.</summary>
        /// <param name="value">The integer to encode.</param>
        /// <param name="width">The output length in bytes.</param>
        /// <returns>The fixed-width big-endian representation.</returns>
        internal static byte[] FixedWidth(GXBigInteger value, int width)
        {
            byte[] raw = value.ToArray();
            if (raw.Length > width)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
            byte[] result = new byte[width];
            Array.Copy(raw, 0, result, width - raw.Length, raw.Length);
            return result;
        }

        /// <summary>
        /// Validates that a public key has canonical coordinates and lies on its declared elliptic curve.
        /// </summary>
        /// <remarks>
        /// Checks the public point against the field bounds and curve equation.
        /// </remarks>
        /// <param name="publicKey">The public key.</param>
        public static void Validate(GXPublicKey publicKey)
        {
            if (publicKey == null)
            {
                throw new ArgumentNullException("Invalid public key.");
            }
            GXByteBuffer bb = new GXByteBuffer();
            bb.Set(publicKey.RawValue);
            int size = SchemeSize(publicKey.Scheme);
            GXBigInteger x = new GXBigInteger(bb.SubArray(1, size));
            GXBigInteger y = new GXBigInteger(bb.SubArray(1 + size, size));
            GXCurve curve = new GXCurve(publicKey.Scheme);
            // On-curve congruence alone also accepts noncanonical coordinates x+p/y+p.
            if (x.Compare(curve.P) >= 0 || y.Compare(curve.P) >= 0)
            {
                throw new ArgumentException("Public key coordinates must be canonical field elements.");
            }
            y.Multiply(y);
            y.Mod(curve.P);

            GXBigInteger tmpX = new GXBigInteger(x);
            tmpX.Multiply(x);
            tmpX.Mod(curve.P);
            tmpX.Add(curve.A);
            tmpX.Multiply(x);
            tmpX.Add(curve.B);
            tmpX.Mod(curve.P);
            if (y.Compare(tmpX) != 0)
            {
                throw new ArgumentException("Public key validate failed. Public key is not valid ECDSA public key.");
            }
        }
    }
}
