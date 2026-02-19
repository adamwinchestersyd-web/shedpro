using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;

namespace Resolv.WPF
{
    // Code in this file (currently) based off http://www.blackwasp.co.uk/rgbhsl.aspx


    // An HLS color
    public struct AlphaHlsColor
    {
        private decimal _a;
        private decimal _h;
        private decimal _l;
        private decimal _s;


        public decimal A
        {
            get { return _a; }
            set
            {
                _a = value;
                SanitizeValue(ref _a);
            }
        }


        public decimal H
        {
            get { return _h; }
            set
            {
                _h = value;
                //SanitizeValue(ref _h);
            }
        }


        public decimal L
        {
            get { return _l; }
            set
            {
                _l = value;
                SanitizeValue(ref _l);
            }
        }

        
        public decimal S
        {
            get { return _s; }
            set
            {
                _s = value;
                SanitizeValue(ref _s);
            }
        }


        private void SanitizeValue(ref decimal value)
        {
            if (value > 1M)
                value = 1M;
            else if (value < 0M)
                value = 0M;
        }


        private byte PercentageToByte(decimal percentage)
        {
            return (byte)(percentage * 255M);
        }


        public Color ToAlphaRgb()
        {

            if (this.S == 0M)
            {
                byte l = PercentageToByte(this.L);
                return Color.FromArgb(PercentageToByte(this.A), l, l, l);
            }
                
            
            return GetRGBFromHSLWithChroma();
        }



        private Color GetRGBFromHSLWithChroma()
        {
            decimal min, max, h;

            h = this.H / 360M;

            max = this.L < 0.5M ? this.L * (1 + this.S) : (this.L + this.S) - (this.L * this.S);
            min = (this.L * 2M) - max;

            
            byte r = PercentageToByte(ComponentFromHue(min, max, h + (1M / 3M)));
            byte g = PercentageToByte(ComponentFromHue(min, max, h));
            byte b = PercentageToByte(ComponentFromHue(min, max, h - (1M / 3M)));

            return Color.FromArgb(PercentageToByte(this.A), r, g, b);
        }



        private decimal ComponentFromHue(decimal m1, decimal m2, decimal h)
        {
            h = (h + 1M) % 1M;

            if ((h * 6M) < 1)
                return m1 + (m2 - m1) * 6M * h;

            if ((h * 2M) < 1)
                return m2;

            if ((h * 3M) < 2)
                return m1 + (m2 - m1) * ((2M / 3M) - h) * 6M;
            
            return m1;
        }
    }


    /// <summary>
    /// Contains extensions to the WPF color class
    /// </summary>
    public static class ColorExtensions
    {
        /// <summary>
        /// Lighten or darken the specified colour by a specified multiplier. 
        /// </summary>
        /// <param name="color"></param>
        /// <param name="factor">The multiplier to use for adjusting the lightness by. 
        /// 
        /// To make a colour twice as bright, specify 2.0. To make a colour half as 
        /// bright, specify 0.5
        /// </param>
        /// <returns></returns>
        public static Color AdjustLightnessByFactor(this Color color, double factor)
        {
            var hlsColor = color.ToAplhaHls();

            hlsColor.L *= (decimal)factor;

            return hlsColor.ToAlphaRgb();
        }


        /// <summary>
        /// Lighten or darken the specified colour by a amount. Specify a positive or negative amount.
        /// </summary>
        /// <param name="color"></param>
        /// <param name="amount">The amount to add or remove from the Lightness value</param>
        /// <returns></returns>
        public static Color AdjustLightnessByAbsolute(this Color color, double amount)
        {
            var hlsColor = color.ToAplhaHls();

            hlsColor.L += (decimal)amount;

            return hlsColor.ToAlphaRgb();
        }


        /// <summary>
        /// Converts the WPF ARGB colour to an AHLS value.
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static AlphaHlsColor ToAplhaHls(this Color color)
        {
            AlphaHlsColor result = new AlphaHlsColor();

            decimal a = ChannelByteToDecimal(color.A);
            decimal r = ChannelByteToDecimal(color.R);
            decimal g = ChannelByteToDecimal(color.G);
            decimal b = ChannelByteToDecimal(color.B);

            decimal max = Math.Max(Math.Max(r, g), b);
            decimal min = Math.Min(Math.Min(r, g), b);
            decimal chroma = max - min;

            result.A = a;

            result.L = GetL(max, min);

            if (chroma != 0)
            {
                result.H = GetH(r, g, b, max, chroma);
                result.S = GetS(result.L, chroma);
            }
            return result;
        }

        private static decimal ChannelByteToDecimal(byte level)
        {
            return (decimal)level / 255M;
        }

        private static decimal GetL(decimal max, decimal min)
        {
            return (max + min) / 2M;
        }

        private static decimal GetH(decimal r, decimal g, decimal b, decimal max, decimal chroma)
        {
            decimal h;
            if (r == max)
                h = ((g - b) / chroma);
            else if (g == max)
                h = ((b - r) / chroma) + 2M;
            else
                h = ((r - g) / chroma) + 4M;
            return 60M * ((h + 6M) % 6M);
        }

        private static decimal GetS(decimal l, decimal chroma)
        {
            return l <= 0.5M ? chroma / (l * 2M) : chroma / (2M - 2M * l);
        }

    }

}
