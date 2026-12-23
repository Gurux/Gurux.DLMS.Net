// Gurux Ltd. SPDX-License-Identifier: GPL-2.0-only OR LicenseRef-Gurux-Commercial
using System;
using System.Collections.Generic;
using System.Linq;
using Gurux.DLMS.Ecdsa;

namespace Gurux.DLMS.ASN
{
    /// <summary>Local DER trust for Security Setup method 6, independent of OS roots.</summary>
    public sealed class GXCertificateTrust
    {
        private GXCertificateTrust() { }

        private static byte[] part(byte[] data, int start, int count)
        {
            byte[] result = new byte[count];
            Array.Copy(data, start, result, 0, count);
            return result;
        }

        private static bool matches(byte[] data, params byte[] expected) => same(data, expected);
        private static bool same(byte[] a, byte[] b) => a.SequenceEqual(b);

        private static void require(bool valid)
        {
            if (!valid) throw new FormatException("Invalid DLMS certificate");
        }

        private sealed class Reader
        {
            internal byte[] data;
            internal int pos;
            internal Reader(byte[] value) { data = value; }
            internal bool more() { return pos < data.Length; }
            internal int peek() { require(more()); return data[pos] & 255; }

            internal byte[] take(int tag)
            {
                require(peek() == tag && data.Length - pos >= 2);
                ++pos;
                int n = data[pos++] & 255;
                if (n >= 128)
                {
                    int count = n & 127;
                    require(count > 0 && count <= 2 && count <= data.Length - pos && peek() != 0);
                    n = data[pos++] & 255;
                    if (count == 2) n = 256 * n + (data[pos++] & 255);
                    require(n >= 128);
                }
                require(n <= data.Length - pos);
                byte[] result = part(data, pos, n);
                pos += n;
                return result;
            }

            internal Reader sequence() { return new Reader(take(48)); }
            internal void end() { require(!more()); }
            internal int smallNumber()
            {
                byte[] raw = take(2);
                require(raw.Length > 0 && raw.Length <= 2 && (raw[0] & 128) == 0);
                if (raw.Length == 1) return raw[0] & 255;
                require(raw[0] != 0 || (raw[1] & 128) != 0);
                return 256 * (raw[0] & 255) + (raw[1] & 255);
            }

            internal byte[] scalar(int width)
            {
                byte[] raw = take(2);
                require(raw.Length > 0 && (raw[0] & 128) == 0);
                int start = raw[0] == 0 ? 1 : 0;
                if (start == 1) require(raw.Length > 1 && (raw[1] & 128) != 0);
                int size = raw.Length - start;
                require(size <= width);
                byte[] value = new byte[width];
                for (int i = 0; i < size; ++i) value[width - size + i] = raw[start + i];
                return value;
            }

            internal long date()
            {
                int tag = peek();
                require(tag == 23 || tag == 24);
                byte[] value = take(tag);
                require(value.Length == (tag == 23 ? 13 : 15) && value[value.Length - 1] == 90);
                int year = 0;
                for (int i = 0; i < value.Length - 1; ++i)
                    require(value[i] >= 48 && value[i] <= 57);
                int i0 = value.Length - 11;
                for (int i = 0; i < i0; ++i) year = year * 10 + value[i] - 48;
                if (tag == 23) year += year < 50 ? 2000 : 1900;
                int month = pair(value, i0), day = pair(value, i0 + 2);
                int hour = pair(value, i0 + 4), minute = pair(value, i0 + 6), second = pair(value, i0 + 8);
                return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc).Ticks;
            }

            private static int pair(byte[] value, int i)
            {
                return 10 * (value[i] - 48) + value[i + 1] - 48;
            }
        }

        private static bool title(byte[] subject)
        {
            Reader name = new Reader(subject);
            int count = 0;
            while (name.more())
            {
                Reader set = new Reader(name.take(49));
                while (set.more())
                {
                    Reader field = set.sequence();
                    if (!matches(field.take(6), 85, 4, 3)) continue;
                    ++count;
                    int tag = field.peek();
                    if (tag != 12 && tag != 19) return false;
                    byte[] cn = field.take(tag);
                    field.end();
                    if (cn.Length != 16) return false;
                    for (int i = 0; i < cn.Length; ++i)
                    {
                        int c = cn[i];
                        if (!(c >= 48 && c <= 57 || c >= 65 && c <= 70 || c >= 97 && c <= 102))
                            return false;
                    }
                }
            }
            return count == 1;
        }

        private sealed class Cert
        {
            internal byte[] subject, issuer, point, tbs, signature;
            internal bool ca, current, anchor, visited;
            internal int usage, limit = 65535, depth;

            private void extensions(Reader items)
            {
                var seen = new HashSet<string>();
                while (items.more())
                {
                    Reader ext = items.sequence();
                    byte[] oid = ext.take(6);
                    require(seen.Add(Convert.ToBase64String(oid)));
                    bool critical = ext.peek() == 1;
                    if (critical) require(matches(ext.take(1), 255));
                    Reader value = new Reader(ext.take(4));
                    ext.end();
                    if (matches(oid, 85, 29, 19))
                    {
                        Reader flags = value.sequence();
                        value.end();
                        if (flags.more())
                        {
                            require(matches(flags.take(1), 255));
                            ca = true;
                            if (flags.more()) limit = flags.smallNumber();
                        }
                        flags.end();
                    }
                    else if (matches(oid, 85, 29, 15))
                    {
                        byte[] bits = value.take(3);
                        value.end();
                        require(bits.Length == 2 && (bits[0] & 255) < 8);
                        usage = bits[1] & 255;
                        require((usage & ((1 << bits[0]) - 1)) == 0);
                    }
                    else require(!critical && !matches(oid, 85, 29, 30));
                }
            }

            internal Cert(byte[] raw, long now)
            {
                require(raw.Length > 0 && raw.Length <= 8192);
                Reader input = new Reader(raw);
                Reader body = input.sequence();
                input.end();
                Reader fields = body.sequence();
                tbs = part(body.data, 0, body.pos);
                require(matches(fields.take(160), 2, 1, 2));
                byte[] serial = fields.take(2);
                require(serial.Length > 0 && serial.Length <= 21 && (serial[0] & 128) == 0);
                byte[] algorithm = fields.take(48);
                require(same(algorithm, body.take(48)));
                Reader alg = new Reader(algorithm);
                byte[] id = alg.take(6);
                alg.end();
                int width = matches(id, 42,134,72,206,61,4,3,2) ? 32 : 48;
                require(width == 32 || matches(id, 42,134,72,206,61,4,3,3));
                issuer = fields.take(48);
                Reader times = fields.sequence();
                long start = times.date(), end = times.date();
                times.end();
                current = now >= start && now <= end;
                subject = fields.take(48);
                require(issuer.Length != 0 && subject.Length != 0);
                Reader key = fields.sequence();
                Reader curve = key.sequence();
                require(matches(curve.take(6), 42,134,72,206,61,2,1));
                byte[] named = curve.take(6);
                curve.end();
                int size = matches(named, 42,134,72,206,61,3,1,7) ? 32 : 48;
                require(size == 32 || matches(named, 43,129,4,0,34));
                byte[] keyBits = key.take(3);
                key.end();
                require(keyBits.Length == 2 * size + 2 && keyBits[0] == 0 && keyBits[1] == 4);
                point = part(keyBits, 1, keyBits.Length - 1);
                GXEcdsa.Validate(GXPublicKey.FromRawBytes(point));
                Reader wrapper = new Reader(fields.take(163));
                fields.end();
                extensions(wrapper.sequence());
                wrapper.end();
                byte[] sig = body.take(3);
                body.end();
                require(sig.Length > 1 && sig[0] == 0);
                Reader outer = new Reader(part(sig, 1, sig.Length - 1));
                Reader pair = outer.sequence();
                outer.end();
                byte[] r = pair.scalar(width), s = pair.scalar(width);
                pair.end();
                signature = new byte[2 * width];
                for (int i = 0; i < width; ++i)
                {
                    signature[i] = r[i];
                    signature[i + width] = s[i];
                }
            }

            internal bool issuedBy(Cert parent)
            {
                return same(issuer, parent.subject) && signature.Length + 1 == parent.point.Length &&
                    new GXEcdsa(GXPublicKey.FromRawBytes(parent.point)).Verify(signature, tbs);
            }
        }

        /// <summary>Check DER against one exact pin or a chain to explicit local CA roots.</summary>
        public static bool Accept(byte[] der, int bits, byte[] pin,
            IEnumerable<byte[]> roots, IEnumerable<byte[]> intermediates)
        {
            try
            {
                long now = DateTime.UtcNow.Ticks;
                Cert target = new Cert(der, now);
                if (!target.current || (bits != 256 && bits != 384)) return false;
                if (target.ca)
                {
                    if (pin != null || (target.usage & 4) == 0 || same(target.issuer, target.subject)) return false;
                    target.depth = 1;
                }
                else if (target.point.Length != 1 + bits / 4 || !title(target.subject) ||
                    (target.usage != 128 && target.usage != 8 && target.usage != 136)) return false;
                if (pin != null) return same(der, pin);
                List<Cert> parents = new List<Cert>();
                for (int kind = 0; kind < 2; ++kind)
                {
                    foreach (byte[] raw in (kind == 0 ? roots : intermediates))
                    {
                        Cert parent = new Cert(raw, now);
                        if (!parent.ca || !parent.current || (parent.usage & 4) == 0) continue;
                        parent.anchor = kind == 0;
                        parents.Add(parent);
                    }
                }
                // Breadth first ensures each CA is visited at the smallest possible depth.
                List<Cert> pending = new List<Cert>();
                pending.Add(target);
                for (int i = 0; i < pending.Count; ++i)
                {
                    Cert child = pending[i];
                    foreach (Cert parent in parents)
                    {
                        if (parent.visited || parent.limit < child.depth || !child.issuedBy(parent)) continue;
                        parent.visited = true;
                        if (parent.anchor)
                        {
                            if (parent.issuedBy(parent)) return true;
                        }
                        else if (child.depth < 16)
                        {
                            parent.depth = child.depth + 1;
                            pending.Add(parent);
                        }
                    }
                }
            }
            catch (Exception) { return false; }
            return false;
        }
    }
}

