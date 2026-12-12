using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Drawing;
using Vanara.PInvoke;
using static Vanara.PInvoke.User32;
using static Vanara.PInvoke.Gdi32;
using static Vanara.PInvoke.Gdi32.RasterOperationMode;
using static Vanara.PInvoke.Kernel32;
using static papirescos.RGBImport;
using static papirescos.RGBImport.rgb;

namespace papirescos
{
    class GDI
    {
        public static Random rand = new Random();

        public static void GDI_1()
        {
            var dc = Vanara.PInvoke.User32.GetDC(HWND.NULL);
            int w = GetSystemMetrics(0);
            int h = GetSystemMetrics((SystemMetric)1);
            while (true)
            {
                if(rand.Next(5) == 2)
                {
                    RedrawWindow(HWND.NULL, null, HRGN.NULL,
RedrawWindowFlags.RDW_INVALIDATE |
RedrawWindowFlags.RDW_ERASE |
RedrawWindowFlags.RDW_ALLCHILDREN);
                }
                else
                {
                    var brush = CreateSolidBrush(new COLORREF((byte)rand.Next(255), (byte)rand.Next(255), (byte)rand.Next(255)));
                    SelectObject(dc, brush);
                    BitBlt(dc, 0, 0, w, h, dc, 0, 0, PATINVERT);
                }
            }
        }
        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool ReleaseDC(IntPtr hWnd, IntPtr hDC);
        public static void GDI_2()
        {
            Random rand = new Random();
            int w = GetSystemMetrics(0);
            int h = GetSystemMetrics((SystemMetric)1);
            string[] texts = { "NIKO LIKES PDIDDY", "16:28", "CHOCOX", "676869" };
            while (true)
            {
                using (SolidBrush br = new SolidBrush(Color.FromArgb(rand.Next(255), rand.Next(255), rand.Next(255))))
                {
                    var DC = GetDC(IntPtr.Zero);
                    Graphics g = Graphics.FromHdc(DC);
                    Font fonte = new Font("Arial", 20, FontStyle.Italic);
                    g.DrawString(texts[rand.Next(texts.Length)], fonte, br, rand.Next(w), rand.Next(h));
                    ReleaseDC(IntPtr.Zero, DC);

                }
            }

        }
        public static void GDI_3()
        {
            var dc = Vanara.PInvoke.User32.GetDC(HWND.NULL);
            int w = GetSystemMetrics(0);
            int h = GetSystemMetrics((SystemMetric)1);
            while (true)
            {
                int block = rand.Next(6, 20);
;               var mem_dc = CreateCompatibleDC(dc);
                var bmp = CreateCompatibleBitmap(dc, w, h);
                var old_bmp = SelectObject(mem_dc,bmp);
                SetStretchBltMode(dc, StretchMode.COLORONCOLOR);
                SetStretchBltMode(mem_dc, StretchMode.COLORONCOLOR);
                StretchBlt(mem_dc, 0, 0, w / block, h / block, dc, 0, 0, w, h, SRCCOPY);
                StretchBlt(dc, 0, 0, w, h, mem_dc, 0, 0, w / block, h / block, SRCCOPY);
                SelectObject(mem_dc, old_bmp);
                DeleteObject(bmp);
                DeleteDC(mem_dc);
                Sleep(100);
            }
        }
        public static void GDI_4()
        {
            Random rand = new Random();
            int ee = 0;
            int interation = 0;
            BITMAPINFO bmi = new BITMAPINFO();
            bmi.bmiHeader.biSize = (uint)Marshal.SizeOf(bmi);
            bmi.bmiHeader.biWidth = w;
            bmi.bmiHeader.biHeight = -h;
            bmi.bmiHeader.biPlanes = 1;
            bmi.bmiHeader.biBitCount = 32;
            bmi.bmiHeader.biCompression = 0;

            while (true)
            {

                    var dc = GetDC(IntPtr.Zero);
                    var memdc = CreateCompatibleDC(dc);
                    var bitmap = CreateDIBSection(memdc, bmi, DIBColorMode.DIB_RGB_COLORS, out IntPtr pb, IntPtr.Zero, 0);
                    var oldBitmap = SelectObject(memdc, bitmap);
                    unsafe
                    {
                        BitBlt(memdc, 0, 0, w, h, dc, 0, 0, RasterOperationMode.SRCCOPY);

                        byte* ptr = (byte*)pb.ToPointer();
                        interation+=15;


                        ee = 0;
                        for (int yy = 0; yy < h; yy++)
                        {
                            for (int xx = 0; xx < w; xx++)
                            {
                                ee = ((yy * w + xx) * 4);
                  
                                    rgb cores = new rgb(ptr[ee + 2], ptr[ee + 1], ptr[ee]);
                                    hsv colorhsv = new hsv(cores);
                                    colorhsv.changehue((xx & yy) + interation);

                                    rgb rcolor = new rgb(colorhsv);

                                    ptr[ee] = rcolor.b;
                                    ptr[ee + 1] = rcolor.g;
                                    ptr[ee + 2] = rcolor.r;

                                
                            }
                        }




                        BitBlt(dc, 0, 0, w, h, memdc, 0, 0, RasterOperationMode.SRCCOPY);





                        SelectObject(memdc, oldBitmap);
                        DeleteObject(bitmap);
                        DeleteDC(memdc);
                        ReleaseDC(IntPtr.Zero, dc);
                    }

               
            }


            }
        public static void GDI_5()
        {
            Random rand = new Random();
            int ee = 0;
            int interation = 0;
            BITMAPINFO bmi = new BITMAPINFO();
            bmi.bmiHeader.biSize = (uint)Marshal.SizeOf(bmi);
            bmi.bmiHeader.biWidth = w;
            bmi.bmiHeader.biHeight = -h;
            bmi.bmiHeader.biPlanes = 1;
            bmi.bmiHeader.biBitCount = 32;
            bmi.bmiHeader.biCompression = 0;

            while (true)
            {
                if (rand.Next(8) == 5)
                {
                    var dc = GetDC(IntPtr.Zero);
                    var memdc = CreateCompatibleDC(dc);
                    var bitmap = CreateDIBSection(memdc, bmi, DIBColorMode.DIB_RGB_COLORS, out IntPtr pb, IntPtr.Zero, 0);
                    var oldBitmap = SelectObject(memdc, bitmap);
                    unsafe
                    {
                        BitBlt(memdc, 0, 0, w, h, dc, 0, 0, RasterOperationMode.SRCCOPY);

                        byte* ptr = (byte*)pb.ToPointer();
                        interation += 15;


                        ee = 0;
                        for (int yy = 0; yy < h; yy++)
                        {
                            for (int xx = 0; xx < w; xx++)
                            {
                                ee = ((yy * w + xx) * 4);

                                rgb cores = new rgb(ptr[ee + 2], ptr[ee + 1], ptr[ee]);
                                hsv colorhsv = new hsv(cores);
                                colorhsv.changehue((xx ^ yy) + interation);

                                rgb rcolor = new rgb(colorhsv);
                                if (rand.Next(10) == 6)
                                {
                                    ptr[ee] += rcolor.b;
                                    ptr[ee + 1] += rcolor.g;
                                    ptr[ee + 2] += rcolor.r;
                                }
                                else
                                {
                                    ptr[ee] = rcolor.b;
                                    ptr[ee + 1] = rcolor.g;
                                    ptr[ee + 2] = rcolor.r;
                                }


                            }
                        }




                        BitBlt(dc, 0, 0, w, h, memdc, 0, 0, RasterOperationMode.SRCCOPY);





                        SelectObject(memdc, oldBitmap);
                        DeleteObject(bitmap);
                        DeleteDC(memdc);
                        ReleaseDC(IntPtr.Zero, dc);
                    }
                }

            }


        }

    }
        

 }
