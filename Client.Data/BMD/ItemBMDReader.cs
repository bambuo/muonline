using NVorbis.Contracts;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Client.Data.BMD
{
    public class ItemBMDReader : BaseReader<List<ItemBMD>>
    {
        protected override List<ItemBMD> Read(byte[] buffer)
        {
            const int overhead = sizeof(int) + sizeof(uint); // entry count and trailing CRC
            if (buffer.Length < overhead)
                throw new InvalidDataException("Item table is missing its header or CRC.");

            using var br = new BinaryReader(new MemoryStream(buffer));
            var itemCount = br.ReadInt32();
            int payloadLength = buffer.Length - overhead;
            if (itemCount == 0 && payloadLength == 0)
                return [];

            int recordSize = Marshal.SizeOf<ItemBMD>();
            if (itemCount <= 0 || itemCount > payloadLength / recordSize || payloadLength % itemCount != 0)
                throw new InvalidDataException("Item table does not contain fixed-size records for this client version.");

            int bytesPerItem = payloadLength / itemCount;
            var items = new List<ItemBMD>(itemCount);
            for (int i = 0; i < itemCount; i++)
            {
                var itemBytes = br.ReadBytes(bytesPerItem);
                XOR3(ref itemBytes);
                using var itemReader = new BinaryReader(new MemoryStream(itemBytes));
                var item = itemReader.ReadStruct<ItemBMD>();
                items.Add(item);
            }
            return items;
        }


        private void XOR3(ref byte[] data)
        {
            byte[] XOR_3_KEY = { 0xFC, 0xCF, 0xAB };
            for (int i = 0; i < data.Length; i++)
            {
                data[i] ^= XOR_3_KEY[i % 3];
            }
        }
    }
}
