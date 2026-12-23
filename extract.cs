using System;
using System.IO;
using System.Runtime.InteropServices;

class IconExtractor
{
    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    static extern IntPtr LoadLibraryEx(string lpFileName, IntPtr hFile, uint dwFlags);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    static extern IntPtr FindResource(IntPtr hModule, IntPtr lpName, IntPtr lpType);

    [DllImport("kernel32.dll")]
    static extern IntPtr LoadResource(IntPtr hModule, IntPtr hResInfo);

    [DllImport("kernel32.dll")]
    static extern IntPtr LockResource(IntPtr hResData);

    [DllImport("kernel32.dll")]
    static extern uint SizeofResource(IntPtr hModule, IntPtr hResInfo);

    delegate bool EnumResNameProc(IntPtr hModule, IntPtr lpszType, IntPtr lpszName, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    static extern bool EnumResourceNames(IntPtr hModule, IntPtr lpszType, EnumResNameProc lpEnumFunc, IntPtr lParam);

    static void Main(string[] args)
    {
        if (args.Length < 2 || !File.Exists(args[0])) return;

        IntPtr hMod = LoadLibraryEx(Path.GetFullPath(args[0]), IntPtr.Zero, 2);
        if (hMod == IntPtr.Zero) return;

        byte[] dir = null;

        EnumResourceNames(hMod, (IntPtr)14, (h, t, n, l) =>
        {
            IntPtr hInfo = FindResource(h, n, (IntPtr)14);
            if (hInfo != IntPtr.Zero)
            {
                uint size = SizeofResource(h, hInfo);
                dir = new byte[size];
                Marshal.Copy(LockResource(LoadResource(h, hInfo)), dir, 0, (int)size);
                return false;
            }
            return true;
        }, IntPtr.Zero);

        if (dir == null || dir.Length < 6) return;

        ushort count = BitConverter.ToUInt16(dir, 4);
        using (var bw = new BinaryWriter(File.Create(args[1])))
        {
            bw.Write(dir, 0, 6);
            int offset = 6 + count * 16;
            byte[][] imgs = new byte[count][];

            for (int i = 0; i < count; i++)
            {
                int pos = 6 + i * 14;
                ushort id = BitConverter.ToUInt16(dir, pos + 12);
                IntPtr hImg = FindResource(hMod, (IntPtr)id, (IntPtr)3);
                if (hImg == IntPtr.Zero) continue;

                uint imgSize = SizeofResource(hMod, hImg);
                imgs[i] = new byte[imgSize];
                Marshal.Copy(LockResource(LoadResource(hMod, hImg)), imgs[i], 0, (int)imgSize);

                bw.Write(dir, pos, 12);
                bw.Write(offset);
                offset += (int)imgSize;
            }

            foreach (var img in imgs)
                if (img != null) bw.Write(img);
        }
    }
}
