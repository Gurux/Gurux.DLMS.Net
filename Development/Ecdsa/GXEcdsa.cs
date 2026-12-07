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
        private GXPublicKey PublicKey;

        /// <summary>
        /// Private key.
        /// </summary>
        private readonly GXPrivateKey PrivateKey;

        GXCurve curve;

        /// <summary>
        /// Gets the coordinate and scalar width of the selected elliptic curve in bytes.
        /// </summary>
        /// <param name="scheme">The elliptic curve scheme.</param>
        /// <returns>32 for P-256 or 48 for P-384.</returns>
        private static int SchemeSize(Ecc scheme)
        {
            return scheme == Ecc.P256 ? 32 : 48;
        }

        /// <summary>
        /// Initializes signature verification using the supplied public key.
        /// </summary>
        /// <param name="key">Public key.</param>
        public GXEcdsa(GXPublicKey key) : this(key.Scheme)
        {
            PublicKey = key;
        }

        /// <summary>Initializes the curve parameters used by signing, verification, and key agreement.</summary>
        private GXEcdsa(Ecc scheme)
        {
            curve = new GXCurve(scheme);
        }

        /// <summary>
        /// Initializes signing and key agreement using the supplied private key.
        /// </summary>
        /// <param name="key">Private key.</param>
        public GXEcdsa(GXPrivateKey key) : this(key.Scheme)
        {
            PrivateKey = key;
        }

        /// <summary>
        /// Hashes and signs data using the configured private key and the hash algorithm for its curve.
        /// </summary>
        /// <param name="data">Data to sign.</param>
        /// <returns>The fixed-width signature integers r and s concatenated in big-endian order.</returns>
#if !WINDOWS_UWP
        public byte[] Sign(byte[] data)
        {
#if !NET5_0_OR_GREATER || WINDOWS_UWP
            if (PrivateKey == null)
            {
                throw new ArgumentException("Invalid private key.");
            }
            GXBigInteger msg;
            if (PrivateKey.Scheme == Ecc.P256)
            {
                using (SHA256 sha = SHA256.Create())
                {
                    msg = new GXBigInteger(sha.ComputeHash(data));
                }
            }
            else if (PrivateKey.Scheme == Ecc.P384)
            {
                using (SHA384 sha = SHA384.Create())
                {
                    msg = new GXBigInteger(sha.ComputeHash(data));
                }
            }
            else
            {
                throw new ArgumentOutOfRangeException("Invalid private key scheme.");
            }

            // R = k * G, r = R[x]
            GXBigInteger k = GetRandomNumber(PrivateKey.Scheme);

            GXBigInteger pk = new GXBigInteger(PrivateKey.RawValue);
            GXEccPoint R = new GXEccPoint(new GXBigInteger(), new GXBigInteger());
            GXShamirs.PointMulti(curve, R, curve.G, k);
            GXBigInteger r = new GXBigInteger(R.x);
            r.Mod(curve.N);
            //s = (k ^ -1 * (e + d * r)) mod n
            GXBigInteger s = new GXBigInteger(pk);
            s.Multiply(r);
            s.Add(msg);
            GXBigInteger kinv = new GXBigInteger(k);
            kinv.Inv(curve.N);
            s.Multiply(kinv);
            s.Mod(curve.N);
            GXByteBuffer signature = new GXByteBuffer();
            signature.Set(r.ToArray(false));
            signature.Set(s.ToArray(false));
            return signature.Array();
#else
            ECParameters p = new ECParameters();
            p.D = PrivateKey.RawValue;
            p.Q = new ECPoint() { X = PrivateKey.GetPublicKey().X, Y = PrivateKey.GetPublicKey().Y };
            p.Curve = PrivateKey.Scheme == Ecc.P256 ? ECCurve.NamedCurves.nistP256 : ECCurve.NamedCurves.nistP384;
            ECDsa ecdsa = ECDsa.Create(p);
            return ecdsa.SignData(data,
                PrivateKey.Scheme == Ecc.P256 ? HashAlgorithmName.SHA256 : HashAlgorithmName.SHA384);
#endif
        }

#endif //!WINDOWS_UWP

        /// <summary>
        /// Derives an ECDH shared secret using the configured private key and the peer public key.
        /// </summary>
        /// <param name="publicKey">Public key.</param>
        /// <returns>The big-endian x-coordinate of the shared curve point.</returns>
        public byte[] GenerateSecret(GXPublicKey publicKey)
        {
            if (PrivateKey == null)
            {
                throw new ArgumentNullException("Invalid private key.");
            }
            if (PrivateKey.Scheme != publicKey.Scheme)
            {
                throw new ArgumentNullException("Private key scheme is different than public key.");
            }
            GXBigInteger pk = new GXBigInteger(PrivateKey.RawValue);

            GXByteBuffer bb = new GXByteBuffer();
            bb.Set(publicKey.RawValue);
            int size = SchemeSize(PrivateKey.Scheme);
            GXBigInteger x = new GXBigInteger(bb.SubArray(1, size));
            GXBigInteger y = new GXBigInteger(bb.SubArray(1 + size, size));
            GXEccPoint p = new GXEccPoint(x, y);
            GXCurve curve = new GXCurve(PrivateKey.Scheme);
            GXEccPoint ret = new GXEccPoint(null, null);
            GXShamirs.PointMulti(curve, ret, p, pk);
            return ret.x.ToArray();
        }

        /// <summary>
        /// Generate public and private key pair.
        /// </summary>
        /// <returns>Generated public and private keys.</returns>
        /// <param name="scheme">The elliptic curve scheme.</param>
        public static KeyValuePair<GXPublicKey, GXPrivateKey> GenerateKeyPair(Ecc scheme)
        {
#if !NET5_0_OR_GREATER || WINDOWS_UWP
            byte[] raw = GetRandomNumber(scheme).ToArray(false);
            GXPrivateKey pk = GXPrivateKey.FromRawBytes(raw);
            GXPublicKey pub = pk.GetPublicKey();
            return new KeyValuePair<GXPublicKey, GXPrivateKey>(pub, pk);
#else
            ECCurve curve = scheme == Ecc.P256 ? ECCurve.NamedCurves.nistP256 : ECCurve.NamedCurves.nistP384;
            ECDsa ecdsa = ECDsa.Create(curve);
            ecdsa.GenerateKey(curve);
            var p = ecdsa.ExportParameters(true);
            GXPrivateKey pk = GXPrivateKey.FromRawBytes(p.D);
            GXByteBuffer tmp = new GXByteBuffer();
            tmp.SetUInt8(4);
            tmp.Set(p.Q.X);
            tmp.Set(p.Q.Y);
            GXPublicKey pub = GXPublicKey.FromRawBytes(tmp.Array());
            pk.publicKey = pub;
            return new KeyValuePair<GXPublicKey, GXPrivateKey>(pub, pk);
#endif
        }

#if !WINDOWS_UWP

        /// <summary>
        /// Verify that signature matches the data.
        /// </summary>
        /// <param name="signature">Generated signature.</param>
        /// <param name="data">The original data whose signature is being verified.</param>
        /// <returns>True if the signature is valid; otherwise, false.</returns>
        public bool Verify(byte[] signature, byte[] data)
        {
#if NET5_0_OR_GREATER
            // WebAssembly has no platform ECDSA provider. Reuse the managed verifier.
            if (!OperatingSystem.IsBrowser())
            {
                if (PublicKey == null)
                {
                    if (PrivateKey == null)
                    {
                        throw new ArgumentNullException("Invalid private key.");
                    }
                    PublicKey = PrivateKey.GetPublicKey();
                }
                ECParameters p = new ECParameters();
                if (PrivateKey != null)
                {
                    p.D = PrivateKey.RawValue;
                }
                p.Q = new ECPoint() { X = PublicKey.X, Y = PublicKey.Y };
                p.Curve = PublicKey.Scheme == Ecc.P256 ? ECCurve.NamedCurves.nistP256 : ECCurve.NamedCurves.nistP384;
                using (ECDsa ecdsa = ECDsa.Create(p))
                {
                    return ecdsa.VerifyData(data, signature,
                        PublicKey.Scheme == Ecc.P256 ? HashAlgorithmName.SHA256 : HashAlgorithmName.SHA384);
                }
            }
#endif
            return VerifyManaged(signature, data);
        }

        /// <summary>Verify a fixed-width ECDSA signature against a SHA-256 or SHA-384 digest.</summary>
        /// <param name="signature">Concatenated fixed-width r and s integers.</param>
        /// <param name="hash">The caller-selected digest; longer digests are truncated to the subgroup bit length.</param>
        /// <returns>True if the signature is valid for the supplied hash; otherwise, false.</returns>
        public bool VerifyHash(byte[] signature, byte[] hash)
        {
            if (PublicKey == null)
            {
                if (PrivateKey == null) throw new ArgumentNullException("Invalid private key.");
                PublicKey = PrivateKey.GetPublicKey();
            }
            if (hash == null || (hash.Length != 32 && hash.Length != 48) || signature == null || signature.Length != 2 * SchemeSize(PublicKey.Scheme)) return false;
#if NET5_0_OR_GREATER
            if (!OperatingSystem.IsBrowser())
            {
                var parameters = new ECParameters
                {
                    Q = new ECPoint { X = PublicKey.X, Y = PublicKey.Y },
                    Curve = PublicKey.Scheme == Ecc.P256 ? ECCurve.NamedCurves.nistP256 : ECCurve.NamedCurves.nistP384
                };
                using (ECDsa ecdsa = ECDsa.Create(parameters)) return ecdsa.VerifyHash(hash, signature);
            }
#endif
            return VerifyHashManaged(signature, hash);
        }

        // Verification operates only on public values; no secret scalar uses this path.
        /// <summary>Hashes data using the curve-specific digest and verifies its signature with managed arithmetic.</summary>
        private bool VerifyManaged(byte[] signature, byte[] data)
        {
            if (PublicKey == null)
            {
                if (PrivateKey == null) throw new ArgumentNullException("Invalid private key.");
                PublicKey = PrivateKey.GetPublicKey();
            }
            byte[] hash;
            if (PublicKey.Scheme == Ecc.P256) { using (var sha = SHA256.Create()) hash = sha.ComputeHash(data); }
            else { using (var sha = SHA384.Create()) hash = sha.ComputeHash(data); }
            return VerifyHashManaged(signature, hash);
        }
        /// <summary>Verifies signature and public-point bounds, then evaluates the ECDSA verification equation.</summary>
        private bool VerifyHashManaged(byte[] signature, byte[] hash)
        {
            if (PublicKey == null)
            {
                if (PrivateKey == null) throw new ArgumentNullException("Invalid private key.");
                PublicKey = PrivateKey.GetPublicKey();
            }
            if (hash == null || (hash.Length != 32 && hash.Length != 48)) return false;
            int size = SchemeSize(PublicKey.Scheme);
            if (signature == null || signature.Length != size * 2) return false;
            BigInteger n = Unsigned(curve.N.ToArray(false));
            BigInteger p = Unsigned(curve.P.ToArray(false));
            BigInteger a = Unsigned(curve.A.ToArray(false));
            BigInteger b = Unsigned(curve.B.ToArray(false));
            BigInteger r = Unsigned(signature, 0, size), s = Unsigned(signature, size, size);
            if (r <= 0 || s <= 0 || r >= n || s >= n) return false;
            var q = new VerificationPoint(Unsigned(PublicKey.X), Unsigned(PublicKey.Y));
            if (q.X < 0 || q.X >= p || q.Y < 0 || q.Y >= p || Mod(q.Y * q.Y - q.X * q.X * q.X - a * q.X - b, p) != 0) return false;
            // FIPS ECDSA uses the leftmost min(hash bits, subgroup bits) bits.
            BigInteger message = Unsigned(hash, 0, Math.Min(hash.Length, size));
            BigInteger w = BigInteger.ModPow(s, n - 2, n);
            var g = new VerificationPoint(Unsigned(curve.G.x.ToArray(false)), Unsigned(curve.G.y.ToArray(false)));
            var result = AddVerificationPoints(
                MultiplyVerificationPoint(g, message * w % n, p, a),
                MultiplyVerificationPoint(q, r * w % n, p, a), p, a);
            return result != null && result.X % n == r;
        }

        /// <summary>Stores an affine curve point used only for public signature verification.</summary>
        private sealed class VerificationPoint
        {
            internal readonly BigInteger X, Y;
            /// <summary>Initializes the affine coordinates of a public verification point.</summary>
            internal VerificationPoint(BigInteger x, BigInteger y) { X = x; Y = y; }
        }
        /// <summary>Reads a big-endian byte array as a nonnegative integer.</summary>
        private static BigInteger Unsigned(byte[] value)
        {
            return Unsigned(value, 0, value.Length);
        }
        /// <summary>Reads a big-endian byte range as a nonnegative integer.</summary>
        private static BigInteger Unsigned(byte[] value, int offset, int count)
        {
            var littleEndian = new byte[count + 1];
            for (int i = 0; i < count; ++i) littleEndian[i] = value[offset + count - 1 - i];
            return new BigInteger(littleEndian);
        }
        /// <summary>Reduces an integer to the nonnegative residue modulo the field prime.</summary>
        private static BigInteger Mod(BigInteger value, BigInteger p)
        {
            value %= p;
            return value.Sign < 0 ? value + p : value;
        }
        // Null represents the point at infinity. Handle equal/inverse points explicitly.
        /// <summary>Adds affine verification points; a null reference represents the point at infinity.</summary>
        private static VerificationPoint AddVerificationPoints(VerificationPoint left, VerificationPoint right, BigInteger p, BigInteger a)
        {
            if (left == null) return right;
            if (right == null) return left;
            BigInteger numerator, denominator;
            if (left.X == right.X)
            {
                if (Mod(left.Y + right.Y, p) == 0) return null;
                numerator = 3 * left.X * left.X + a;
                denominator = 2 * left.Y;
            }
            else { numerator = right.Y - left.Y; denominator = right.X - left.X; }
            BigInteger slope = Mod(numerator * BigInteger.ModPow(Mod(denominator, p), p - 2, p), p);
            BigInteger x = Mod(slope * slope - left.X - right.X, p);
            return new VerificationPoint(x, Mod(slope * (left.X - x) - left.Y, p));
        }
        /// <summary>Multiplies a public verification point by a scalar using variable-time projective arithmetic.</summary>
        private static VerificationPoint MultiplyVerificationPoint(VerificationPoint point, BigInteger scalar, BigInteger p, BigInteger a)
        {
            if (point == null || scalar <= 0) return null;
            // Public verification only. Jacobian coordinates avoid an inversion
            // at every bit; do not reuse this variable-time code for private scalars.
            VerificationProjectivePoint result = null;
            BigInteger bit = BigInteger.One;
            while (bit <= scalar) bit <<= 1;
            for (bit >>= 1; bit > 0; bit >>= 1)
            {
                result = DoubleVerificationPoint(result, p, a);
                if ((scalar & bit) != 0) result = AddVerificationAffinePoint(result, point, p, a);
            }
            if (result == null) return null;
            BigInteger inverse = BigInteger.ModPow(result.Z, p - 2, p);
            BigInteger square = Mod(inverse * inverse, p);
            return new VerificationPoint(Mod(result.X * square, p), Mod(result.Y * square * inverse, p));
        }
        // X/Z^2,Y/Z^3; null is infinity. All non-null Z values are nonzero mod p.
        /// <summary>Stores Jacobian verification coordinates, where the affine point is (X/Z squared, Y/Z cubed).</summary>
        private sealed class VerificationProjectivePoint
        {
            internal readonly BigInteger X, Y, Z;
            /// <summary>Initializes the Jacobian coordinates of a public verification point.</summary>
            internal VerificationProjectivePoint(BigInteger x, BigInteger y, BigInteger z) { X = x; Y = y; Z = z; }
        }
        /// <summary>Doubles a Jacobian verification point; a null reference represents infinity.</summary>
        private static VerificationProjectivePoint DoubleVerificationPoint(VerificationProjectivePoint point, BigInteger p, BigInteger a)
        {
            if (point == null || point.Y == 0) return null;
            BigInteger yy = Mod(point.Y * point.Y, p);
            BigInteger zz = Mod(point.Z * point.Z, p);
            BigInteger s = Mod(4 * point.X * yy, p);
            BigInteger m = Mod(3 * point.X * point.X + a * zz * zz, p);
            BigInteger x = Mod(m * m - 2 * s, p);
            return new VerificationProjectivePoint(x, Mod(m * (s - x) - 8 * yy * yy, p), Mod(2 * point.Y * point.Z, p));
        }
        /// <summary>Adds an affine verification point to a Jacobian point while preserving the infinity representation.</summary>
        private static VerificationProjectivePoint AddVerificationAffinePoint(VerificationProjectivePoint left, VerificationPoint right, BigInteger p, BigInteger a)
        {
            if (left == null) return right == null ? null : new VerificationProjectivePoint(right.X, right.Y, BigInteger.One);
            if (right == null) return left;
            BigInteger zz = Mod(left.Z * left.Z, p);
            BigInteger h = Mod(right.X * zz - left.X, p);
            BigInteger r = Mod(right.Y * zz * left.Z - left.Y, p);
            if (h == 0) return r == 0 ? DoubleVerificationPoint(left, p, a) : null;
            BigInteger hh = Mod(h * h, p);
            BigInteger hhh = Mod(h * hh, p);
            BigInteger v = Mod(left.X * hh, p);
            BigInteger x = Mod(r * r - hhh - 2 * v, p);
            return new VerificationProjectivePoint(x, Mod(r * (v - x) - left.Y * hhh, p), Mod(left.Z * h, p));
        }
#endif //!WINDOWS_UWP


        /// <summary>
        /// Generate random number.
        /// </summary>
        /// <param name="scheme">The elliptic curve scheme.</param>
        /// <returns>Random number.</returns>
        private static GXBigInteger GetRandomNumber(Ecc scheme)
        {
            int size = SchemeSize(scheme);
            byte[] bytes = new byte[size];
            Random random = new Random();
            random.NextBytes(bytes);
            return new GXBigInteger(bytes);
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
                throw new ArgumentException("Public key coordinates must be canonical field elements.");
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
