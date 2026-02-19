using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Printing;
using System.Text;

namespace Resolv.WPF.Printing
{
    public static class PrintingExtensions
    {
        public static string GetFriendlyName(this PageMediaSizeName? sizeName, CultureInfo cultureInfo = null)
        {
            // TODO: Consider providing translations for other languages
            if (sizeName == null)
                return "(NONE)";

            return GetFriendlyName(sizeName.Value, cultureInfo);
        }


        public static string GetFriendlyName(this PageMediaSize size, CultureInfo cultureInfo = null)
        {
            if (size == null || size.PageMediaSizeName == null)
                return "(NONE)";

            return GetFriendlyName(size.PageMediaSizeName.Value, cultureInfo);
        }


        public static string GetFriendlyName(this PageMediaSizeName sizeName, CultureInfo cultureInfo = null)
        {
            switch (sizeName)
            {
                case PageMediaSizeName.BusinessCard:
                    return "Business card";
                case PageMediaSizeName.CreditCard:
                    return "Credit card";
                case PageMediaSizeName.ISOA0:
                    return "A0";
                case PageMediaSizeName.ISOA1:
                    return "A1";
                case PageMediaSizeName.ISOA10:
                    return "A10";
                case PageMediaSizeName.ISOA2:
                    return "A2";
                case PageMediaSizeName.ISOA3:
                    return "A3";
                case PageMediaSizeName.ISOA3Extra:
                    return "A3 Extra";
                case PageMediaSizeName.ISOA3Rotated:
                    return "A3 Rotated";
                case PageMediaSizeName.ISOA4:
                    return "A4";
                case PageMediaSizeName.ISOA4Extra:
                    return "A4 Extra";
                case PageMediaSizeName.ISOA4Rotated:
                    return "A4 Rotated";
                case PageMediaSizeName.ISOA5:
                    return "A5 ";
                case PageMediaSizeName.ISOA5Extra:
                    return "A5 Extra";
                case PageMediaSizeName.ISOA5Rotated:
                    return "A5 Rotated";
                case PageMediaSizeName.ISOA6:
                    return "A6";
                case PageMediaSizeName.ISOA6Rotated:
                    return "A6 Rotated";
                case PageMediaSizeName.ISOA7:
                    return "A7";
                case PageMediaSizeName.ISOA8:
                    return "A8";
                case PageMediaSizeName.ISOA9:
                    return "A9";
                case PageMediaSizeName.ISOB0:
                    return "B0";
                case PageMediaSizeName.ISOB1:
                    return "B1";
                case PageMediaSizeName.ISOB10:
                    return "B10";
                case PageMediaSizeName.ISOB2:
                    return "B2";
                case PageMediaSizeName.ISOB3:
                    return "B3";
                case PageMediaSizeName.ISOB4:
                    return "B4";
                case PageMediaSizeName.ISOB4Envelope:
                    return "B4 Envelope";
                case PageMediaSizeName.ISOB5Envelope:
                    return "B5 Envelope";
                case PageMediaSizeName.ISOB5Extra:
                    return "B5 Extra";
                case PageMediaSizeName.ISOB7:
                    return "B7";
                case PageMediaSizeName.ISOB8:
                    return "B8";
                case PageMediaSizeName.ISOB9:
                    return "B9";
                case PageMediaSizeName.ISOC0:
                    return "C0";
                case PageMediaSizeName.ISOC1:
                    return "C1";
                case PageMediaSizeName.ISOC10:
                    return "C10";
                case PageMediaSizeName.ISOC2:
                    return "C2";
                case PageMediaSizeName.ISOC3:
                    return "C3";
                case PageMediaSizeName.ISOC3Envelope:
                    return "C3 Envelope";
                case PageMediaSizeName.ISOC4:
                    return "C4";
                case PageMediaSizeName.ISOC4Envelope:
                    return "C4 Envelope";
                case PageMediaSizeName.ISOC5:
                    return "C5";
                case PageMediaSizeName.ISOC5Envelope:
                    return "C5 Envelope";
                case PageMediaSizeName.ISOC6:
                    return "C6";
                case PageMediaSizeName.ISOC6C5Envelope:
                    return "C6C5 Envelope";
                case PageMediaSizeName.ISOC6Envelope:
                    return "C6 Envelope";
                case PageMediaSizeName.ISOC7:
                    return "C7";
                case PageMediaSizeName.ISOC8:
                    return "C8";
                case PageMediaSizeName.ISOC9:
                    return "C9";
                case PageMediaSizeName.ISODLEnvelope:
                    return "DL Envelope";
                case PageMediaSizeName.ISODLEnvelopeRotated:
                    return "DL Envelope Rotated";
                case PageMediaSizeName.ISOSRA3:
                    return "SRA 3";
                case PageMediaSizeName.Japan2LPhoto:
                    return "2L Photo";
                case PageMediaSizeName.JapanChou3Envelope:
                    return "Chou 3 Envelope";
                case PageMediaSizeName.JapanChou3EnvelopeRotated:
                    return "Chou 3 Envelope Rotated";
                case PageMediaSizeName.JapanChou4Envelope:
                    return "Chou 4 Envelope";
                case PageMediaSizeName.JapanChou4EnvelopeRotated:
                    return "Chou 4 Envelope Rotated";
                case PageMediaSizeName.JapanDoubleHagakiPostcard:
                    return "Double Hagaki Postcard";
                case PageMediaSizeName.JapanDoubleHagakiPostcardRotated:
                    return "Double Hagaki Postcard Rotated";
                case PageMediaSizeName.JapanHagakiPostcard:
                    return "Hagaki Postcard";
                case PageMediaSizeName.JapanHagakiPostcardRotated:
                    return "Hagaki Postcard Rotated";
                case PageMediaSizeName.JapanKaku2Envelope:
                    return "Kaku 2 Envelope";
                case PageMediaSizeName.JapanKaku2EnvelopeRotated:
                    return "Kaku 2 Envelope Rotated";
                case PageMediaSizeName.JapanKaku3Envelope:
                    return "Kaku 3 Envelope";
                case PageMediaSizeName.JapanKaku3EnvelopeRotated:
                    return "Kaku 3 Envelope Rotated";
                case PageMediaSizeName.JapanLPhoto:
                    return "L Photo";
                case PageMediaSizeName.JapanQuadrupleHagakiPostcard:
                    return "Quadruple Hagaki Postcard";
                case PageMediaSizeName.JapanYou1Envelope:
                    return "You 1 Envelope";
                case PageMediaSizeName.JapanYou2Envelope:
                    return "You 2 Envelope";
                case PageMediaSizeName.JapanYou3Envelope:
                    return "You 3 Envelope";
                case PageMediaSizeName.JapanYou4Envelope:
                    return "You 4 Envelope";
                case PageMediaSizeName.JapanYou4EnvelopeRotated:
                    return "You 4 Envelope Rotated";
                case PageMediaSizeName.JapanYou6Envelope:
                    return "You 6 Envelope";
                case PageMediaSizeName.JapanYou6EnvelopeRotated:
                    return "You 6 Envelope Rotated";
                case PageMediaSizeName.JISB0:
                    return "Japanese Industrial Standard B0";
                case PageMediaSizeName.JISB1:
                    return "Japanese Industrial Standard B1";
                case PageMediaSizeName.JISB10:
                    return "Japanese Industrial Standard B10";
                case PageMediaSizeName.JISB2:
                    return "Japanese Industrial Standard B2";
                case PageMediaSizeName.JISB3:
                    return "Japanese Industrial Standard B3";
                case PageMediaSizeName.JISB4:
                    return "Japanese Industrial Standard B4";
                case PageMediaSizeName.JISB4Rotated:
                    return "Japanese Industrial Standard B4 Rotated";
                case PageMediaSizeName.JISB5:
                    return "Japanese Industrial Standard B5";
                case PageMediaSizeName.JISB5Rotated:
                    return "Japanese Industrial Standard B5 Rotated";
                case PageMediaSizeName.JISB6:
                    return "Japanese Industrial Standard B6";
                case PageMediaSizeName.JISB6Rotated:
                    return "Japanese Industrial Standard B6 Rotated";
                case PageMediaSizeName.JISB7:
                    return "Japanese Industrial Standard B7";
                case PageMediaSizeName.JISB8:
                    return "Japanese Industrial Standard B8";
                case PageMediaSizeName.JISB9:
                    return "Japanese Industrial Standard B9";
                case PageMediaSizeName.NorthAmerica10x11:
                    return "10 x 11";
                case PageMediaSizeName.NorthAmerica10x12:
                    return "10 x 12";
                case PageMediaSizeName.NorthAmerica10x14:
                    return "10 x 14";
                case PageMediaSizeName.NorthAmerica11x17:
                    return "11 x 17";
                case PageMediaSizeName.NorthAmerica14x17:
                    return "14 x 17";
                case PageMediaSizeName.NorthAmerica4x6:
                    return "4 x 6";
                case PageMediaSizeName.NorthAmerica4x8:
                    return "4 x 8";
                case PageMediaSizeName.NorthAmerica5x7:
                    return "5 x 7";
                case PageMediaSizeName.NorthAmerica8x10:
                    return "8 x 10";
                case PageMediaSizeName.NorthAmerica9x11:
                    return "9 x 11";
                case PageMediaSizeName.NorthAmericaArchitectureASheet:
                    return "Architecture A Sheet";
                case PageMediaSizeName.NorthAmericaArchitectureBSheet:
                    return "Architecture B Sheet";
                case PageMediaSizeName.NorthAmericaArchitectureCSheet:
                    return "Architecture C Sheet";
                case PageMediaSizeName.NorthAmericaArchitectureDSheet:
                    return "Architecture D Sheet";
                case PageMediaSizeName.NorthAmericaArchitectureESheet:
                    return "Architecture E Sheet";
                case PageMediaSizeName.NorthAmericaCSheet:
                    return "C Sheet";
                case PageMediaSizeName.NorthAmericaDSheet:
                    return "D Sheet";
                case PageMediaSizeName.NorthAmericaESheet:
                    return "E Sheet";
                case PageMediaSizeName.NorthAmericaExecutive:
                    return "Executive";
                case PageMediaSizeName.NorthAmericaGermanLegalFanfold:
                    return "German Legal Fanfold";
                case PageMediaSizeName.NorthAmericaGermanStandardFanfold:
                    return "German Standard Fanfold";
                case PageMediaSizeName.NorthAmericaLegal:
                    return "Legal";
                case PageMediaSizeName.NorthAmericaLegalExtra:
                    return "Legal Extra";
                case PageMediaSizeName.NorthAmericaLetter:
                    return "Letter";
                case PageMediaSizeName.NorthAmericaLetterExtra:
                    return "Letter Extra";
                case PageMediaSizeName.NorthAmericaLetterPlus:
                    return "Letter Plus";
                case PageMediaSizeName.NorthAmericaLetterRotated:
                    return "Letter Rotated";
                case PageMediaSizeName.NorthAmericaMonarchEnvelope:
                    return "Monarch Envelope";
                case PageMediaSizeName.NorthAmericaNote:
                    return "Note";
                case PageMediaSizeName.NorthAmericaNumber10Envelope:
                    return "#10 Envelope";
                case PageMediaSizeName.NorthAmericaNumber10EnvelopeRotated:
                    return "#10 Envelope Rotated";
                case PageMediaSizeName.NorthAmericaNumber11Envelope:
                    return "#11 Envelope";
                case PageMediaSizeName.NorthAmericaNumber12Envelope:
                    return "#12 Envelope";
                case PageMediaSizeName.NorthAmericaNumber14Envelope:
                    return "#14 Envelope";
                case PageMediaSizeName.NorthAmericaNumber9Envelope:
                    return "#9 Envelope";
                case PageMediaSizeName.NorthAmericaPersonalEnvelope:
                    return "Personal Envelope";
                case PageMediaSizeName.NorthAmericaQuarto:
                    return "Quarto";
                case PageMediaSizeName.NorthAmericaStatement:
                    return "Statement";
                case PageMediaSizeName.NorthAmericaSuperA:
                    return "Super A";
                case PageMediaSizeName.NorthAmericaSuperB:
                    return "Super B";
                case PageMediaSizeName.NorthAmericaTabloid:
                    return "Tabloid";
                case PageMediaSizeName.NorthAmericaTabloidExtra:
                    return "Tabloid Extra";
                case PageMediaSizeName.OtherMetricA3Plus:
                    return "A3 Plus";
                case PageMediaSizeName.OtherMetricA4Plus:
                    return "A4 Plus";
                case PageMediaSizeName.OtherMetricFolio:
                    return "Folio";
                case PageMediaSizeName.OtherMetricInviteEnvelope:
                    return "Invite Envelope";
                case PageMediaSizeName.OtherMetricItalianEnvelope:
                    return "Italian Envelope";
                case PageMediaSizeName.PRC10Envelope:
                    return "People's Republic of China #10 Envelope";
                case PageMediaSizeName.PRC10EnvelopeRotated:
                    return "People's Republic of China #10 Envelope Rotated";
                case PageMediaSizeName.PRC16K:
                    return "People's Republic of China 16K";
                case PageMediaSizeName.PRC16KRotated:
                    return "People's Republic of China 16K Rotated";
                case PageMediaSizeName.PRC1Envelope:
                    return "People's Republic of China #1 Envelope";
                case PageMediaSizeName.PRC1EnvelopeRotated:
                    return "People's Republic of China #1 Envelope Rotated";
                case PageMediaSizeName.PRC2Envelope:
                    return "People's Republic of China #2 Envelope";
                case PageMediaSizeName.PRC2EnvelopeRotated:
                    return "People's Republic of China #2 Envelope Rotated";
                case PageMediaSizeName.PRC32K:
                    return "People's Republic of China 32K";
                case PageMediaSizeName.PRC32KBig:
                    return "People's Republic of China 32K Big";
                case PageMediaSizeName.PRC32KRotated:
                    return "People's Republic of China 32K Rotated";
                case PageMediaSizeName.PRC3Envelope:
                    return "People's Republic of China #3 Envelope";
                case PageMediaSizeName.PRC3EnvelopeRotated:
                    return "People's Republic of China #3 Envelope Rotated";
                case PageMediaSizeName.PRC4Envelope:
                    return "People's Republic of China #4 Envelope";
                case PageMediaSizeName.PRC4EnvelopeRotated:
                    return "People's Republic of China #4 Envelope Rotated";
                case PageMediaSizeName.PRC5Envelope:
                    return "People's Republic of China #5 Envelope";
                case PageMediaSizeName.PRC5EnvelopeRotated:
                    return "People's Republic of China #5 Envelope Rotated";
                case PageMediaSizeName.PRC6Envelope:
                    return "People's Republic of China #6 Envelope";
                case PageMediaSizeName.PRC6EnvelopeRotated:
                    return "People's Republic of China #6 Envelope Rotated";
                case PageMediaSizeName.PRC7Envelope:
                    return "People's Republic of China #7 Envelope";
                case PageMediaSizeName.PRC7EnvelopeRotated:
                    return "People's Republic of China #7 Envelope Rotated";
                case PageMediaSizeName.PRC8Envelope:
                    return "People's Republic of China #8 Envelope";
                case PageMediaSizeName.PRC8EnvelopeRotated:
                    return "People's Republic of China #8 Envelope Rotated";
                case PageMediaSizeName.PRC9Envelope:
                    return "People's Republic of China #9 Envelope";
                case PageMediaSizeName.PRC9EnvelopeRotated:
                    return "People's Republic of China #9 Envelope Rotated";
                case PageMediaSizeName.Roll04Inch:
                    return "4-inch wide roll";
                case PageMediaSizeName.Roll06Inch:
                    return "6-inch wide roll";
                case PageMediaSizeName.Roll08Inch:
                    return "8-inch wide roll";
                case PageMediaSizeName.Roll12Inch:
                    return "12-inch wide roll";
                case PageMediaSizeName.Roll15Inch:
                    return "15-inch wide roll";
                case PageMediaSizeName.Roll18Inch:
                    return "18-inch wide roll";
                case PageMediaSizeName.Roll22Inch:
                    return "22-inch wide roll";
                case PageMediaSizeName.Roll24Inch:
                    return "24-inch wide roll";
                case PageMediaSizeName.Roll30Inch:
                    return "30-inch wide roll";
                case PageMediaSizeName.Roll36Inch:
                    return "36-inch wide roll";
                case PageMediaSizeName.Roll54Inch:
                    return "54-inch wide roll";
                case PageMediaSizeName.Unknown:
                    return "Unknown paper size";

                default:
                    return sizeName.ToString();
            }
        }
    }
}
