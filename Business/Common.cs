using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Data;
using System.Windows.Forms;
using System.IO;
using System.Text.RegularExpressions;

namespace Business
{
    public class Common
    {
        public static bool CheckErrordate(DateTime Datetime)
        {
            DateTime dt1 = new DateTime(1900, 1, 1);
            DateTime dt2 = new DateTime(9999, 12, 31);
            if (dt1 < Datetime && Datetime < dt2)
            {
                return true;
            }
            return false;
        }
        public static string ConvertNumberPhone(string NumberPhone)
        {
            if (!string.IsNullOrEmpty(NumberPhone) && NumberPhone[0] == '0')
            {
                NumberPhone = "84" + NumberPhone.Substring(1); // Thay thế số 0 đầu tiên thành '84'

            }
            return NumberPhone;
        }
        public static DateTime GetDateFromeVNDate(string VNDate)
        {
            char spliter = '/';
            DateTime re = new DateTime();
            try
            {
                string[] date = VNDate.Split(spliter);
                if (int.Parse(date[2].ToString()) < 1900)
                    return re = new DateTime(1900, 1, 1);
                re = new DateTime(int.Parse(date[2]), int.Parse(date[1]), int.Parse(date[0]));

            }
            catch (Exception ex)
            {
                re = new DateTime(1900, 1, 1);
            }
            return re;
        }
        public static DateTime GetDateFromeVNDate(string VNDate, char spliter)
        {
            DateTime re = new DateTime();
            try
            {
                string[] date = VNDate.Split(spliter);
                re = new DateTime(int.Parse(date[2]), int.Parse(date[1]), int.Parse(date[0]));
            }
            catch (Exception ex)
            {
                re = new DateTime(1900, 1, 1);
            }
            return re;
        }
        public static string GetDateTime_US(string VNTime)
        {
            string str = "";
            try
            {
                string[] date = VNTime.Split('/');
                str = date[2] + "/" + date[1] + "/" + date[0];

            }
            catch (Exception ex)
            {
                str = "1990/1/1";
            }
            return str;

        }
        public static string ConvertDatetimeToDate(DateTime Datetime)
        {
            string Date = "";
            try
            {
                Date = Datetime.Day.ToString() + "/" + Datetime.Month.ToString() + "/" + Datetime.Year.ToString();
            }
            catch (Exception ex)
            {
                Date = "";
            }
            return Date;
        }
        public static bool CheckDate(DateTime Date1, DateTime date2, int _Year)
        {
            Date1 = Date1.AddYears(_Year);
            if (Date1 <= date2)
            {
                return true;
            }
            return false;

        }
        public static int GetMaxDayInMonth(int Year, int Month)
        {
            switch (Month)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    {
                        return 31;
                    }
                    break;
                case 4:
                case 6:
                case 9:
                case 11:
                    {
                        return 30;
                    }
                    break;
                case 2:
                    {
                        if (Year % 4 == 0 && Year % 100 != 0 || Year % 400 == 0)
                        {
                            return 29;

                        }
                        else
                        {
                            return 28;
                        }
                    }
                    break;

            }
            return 0;

        }
        #region "Images"
        public byte[] ImageInsert(PictureBox Mypicture)
        {
            MemoryStream Mystream = new MemoryStream();
            Mypicture.Image.Save(Mystream, Mypicture.Image.RawFormat);
            byte[] ArrayImage = Mystream.GetBuffer();
            return ArrayImage;
        }
        public MemoryStream GetImage(byte[] Image)
        {
            MemoryStream Mystream = new MemoryStream(Image);
            return Mystream;
        }
        #endregion
        public TreeNode GetTree(TreeNode Node, string Name)
        {
            TreeNode re = new TreeNode();

            for (int i = 0; i < Node.Nodes.Count; i++)
            {
                if (Node.Nodes[i].Name == Name)
                {
                    re = Node.Nodes[i];
                    return re;
                }
                return GetTree(Node.Nodes[i], Name);
            }
            return re;
        }
        public static string MD5(string text)
        {
            MD5CryptoServiceProvider _md5Hasher = new MD5CryptoServiceProvider();
            byte[] bs = Encoding.UTF8.GetBytes(text);
            bs = _md5Hasher.ComputeHash(bs);
            StringBuilder s = new StringBuilder();
            foreach (byte b in bs)
            {
                s.Append(b.ToString("X2"));
            }
            return s.ToString();
        }
        public static string ConvertToUnSign(string input)
        {
            input = input.Trim();
            for (int i = 0x20; i < 0x30; i++)
            {
                input = input.Replace(((char)i).ToString(), " ");
            }
            Regex regex = new Regex(@"\p{IsCombiningDiacriticalMarks}+");
            string str = input.Normalize(NormalizationForm.FormD);
            string str2 = regex.Replace(str, string.Empty).Replace('đ', 'd').Replace('Đ', 'D');
            while (str2.IndexOf("?") >= 0)
            {
                str2 = str2.Remove(str2.IndexOf("?"), 1);
            }
            return str2;
        }
        #region
        private string replace_special_word(string chuoi)
        {
            chuoi = chuoi.Replace("không mươi không ", "");
            chuoi = chuoi.Replace("không mươi", "lẻ");
            chuoi = chuoi.Replace("i không", "i");
            chuoi = chuoi.Replace("i năm", "i lăm");
            chuoi = chuoi.Replace("một mươi", "mười");
            chuoi = chuoi.Replace("mươi một", "mươi mốt");
            chuoi = chuoi.Replace("lẻ lăm", "lẻ năm");

            return chuoi;
        }
        public string ChuyenSo(string number)
        {
            string[] dv = { "", "mươi", "trăm", "nghìn", "triệu", "tỉ" };
            string[] cs = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
            string doc;
            int i, j, k, n, len, found, ddv, rd;

            len = number.Length;
            number += "ss";
            doc = "";
            found = 0;
            ddv = 0;
            rd = 0;

            i = 0;
            while (i < len)
            {
                //So chu so o hang dang duyet
                n = (len - i + 2) % 3 + 1;

                //Kiem tra so 0
                found = 0;
                for (j = 0; j < n; j++)
                {
                    if (number[i + j] != '0')
                    {
                        found = 1;
                        break;
                    }
                }

                //Duyet n chu so
                if (found == 1)
                {
                    rd = 1;
                    for (j = 0; j < n; j++)
                    {
                        ddv = 1;
                        switch (number[i + j])
                        {
                            case '0':
                                if (n - j == 3) doc += cs[0] + " ";
                                if (n - j == 2)
                                {
                                    if (number[i + j + 1] != '0') doc += "lẻ ";
                                    ddv = 0;
                                }
                                break;
                            case '1':
                                if (n - j == 3) doc += cs[1] + " ";
                                if (n - j == 2)
                                {
                                    doc += "mười ";
                                    ddv = 0;
                                }
                                if (n - j == 1)
                                {
                                    if (i + j == 0) k = 0;
                                    else k = i + j - 1;

                                    if (number[k] != '1' && number[k] != '0')
                                        doc += "mốt ";
                                    else
                                        doc += cs[1] + " ";
                                }
                                break;
                            case '5':
                                if (i + j == len - 1)
                                    doc += "lăm ";
                                else
                                    doc += cs[5] + " ";
                                break;
                            default:
                                doc += cs[(int)number[i + j] - 48] + " ";
                                break;
                        }

                        //Doc don vi nho
                        if (ddv == 1)
                        {
                            doc += dv[n - j - 1] + " ";
                        }
                    }
                }


                //Doc don vi lon
                if (len - i - n > 0)
                {
                    if ((len - i - n) % 9 == 0)
                    {
                        if (rd == 1)
                            for (k = 0; k < (len - i - n) / 9; k++)
                                doc += "tỉ ";
                        rd = 0;
                    }
                    else
                        if (found != 0) doc += dv[((len - i - n + 1) % 9) / 3 + 2] + " ";
                }

                i += n;
            }

            if (len == 1)
                if (number[0] == '0' || number[0] == '5') return cs[(int)number[0] - 48];

            string str1 = doc.Substring(0, 1).ToUpper();
            string str2 = doc.Substring(1, doc.Length - 1);
            string str = str1 + str2;
            return replace_special_word(str) + "đồng";
        }


        #endregion

        #region "Biểu thức chính quy"
        // Số bất kỳ từ 0-9 với 9 ký tự
        public static string Cmnd = "[0-9]{9}";
        public static string PhoneNumber = @"0\d{9,10}";
        public static string Email = @"\w+.@\w+.\w{2,4}";
        public static bool CheckEmail(string Input)
        {
            return Regex.IsMatch(Input, Email);
        }

        #endregion
        #region "Chuan hoa xau"
        private static string ChuanHoa(string str)
        {
            string str1, str2;
            str1 = str.Substring(0, 1).ToUpper();
            str2 = str.Substring(1);
            return str1 + str2;

        }
        public static string ChuanHoaTen(string str)
        {
            return str;
            //string str1 = str.ToUpper().Trim();
            //int index = str1.IndexOf(" ");
            //string str3 = null;
            //while (str1.Length > 0)
            //{
            //    str1 = str1 + " ";
            //    index = str1.IndexOf(" ");
            //    string str2 = str1.Substring(0, index + 1).ToLower();
            //    str3 = str3 + ChuanHoa(str2);
            //    str1 = str1.Substring(index).Trim();
            //}
            //return str3.Trim();

        }
        public static string ChuanHoaDiem(string str)
        {
            string str1 = str.Trim();
            int index = str1.IndexOf(" ");
            float tong = 0;
            int n = 0;
            while (str1.Length > 0)
            {
                n++;
                str1 = str1 + " ";
                index = str1.IndexOf(" ");
                string str2 = str1.Substring(0, index + 1);
                tong = tong + float.Parse(str2);
                str1 = str1.Substring(index).Trim();


            }
            return (tong / n).ToString();


        }
        public static string Daoxau(string str)
        {
            string str1 = "";
            for (int i = str.Length - 1; i >= 0; i--)
            {
                str1 += str[i].ToString();

            }
            return str1;
        }
        #endregion
        #region "Chuyen ve tieng viet khong dau"
        private static string[] VietNamChar = new string[]
        {
           "aAeEoOuUiIdDyY",
           "áàạảãâấầậẩẫăắằặẳẵ",
           "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
           "éèẹẻẽêếềệểễ",
           "ÉÈẸẺẼÊẾỀỆỂỄ",
           "óòọỏõôốồộổỗơớờợởỡ",
           "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",
           "úùụủũưứừựửữ",
           "ÚÙỤỦŨƯỨỪỰỬỮ",
           "íìịỉĩ",
           "ÍÌỊỈĨ",
           "đ",
           "Đ",
           "ýỳỵỷỹ",
           "ÝỲỴỶỸ"
        };
        public static string ReplaceUnicode(string strInput)
        {
            for (int i = 1; i < VietNamChar.Length; i++)
            {
                for (int j = 0; j < VietNamChar[i].Length; j++)
                {
                    strInput = strInput.Replace(VietNamChar[i][j], VietNamChar[0][i - 1]);
                }
            }
            return strInput;
        }
        #endregion
        public static string DocSoHoaDon(string SoHoaDon)
        {
            string str = "";
            str = SoHoaDon;
            try
            {
                str = str.Substring(0, 2);
                switch (str)
                {
                    case "MH":
                        {
                            str = "Phiếu mua hàng";

                        }
                        break;
                    case "BH":
                        {
                            str = "Phiếu bán hàng";

                        }
                        break;
                    case "TH":
                    case "THNCC":
                        {
                            str = "Phiếu trả hàng";
                        }
                        break;
                    case "PK":
                        {
                            str = "Phiếu chi cho khách";
                        }
                        break;
                    case "PT":
                        {
                            str = "Phiếu thu";
                        }
                        break;
                    case "PC":
                        {
                            str = "Chi trả tiền mua hàng";
                        }
                        break;
                    case "DN":
                        {
                            str = "Dư nợ đầu kỳ";
                        }
                        break;
                    case "DM":
                        {
                            str = "Dư nợ đầu kỳ bên mua";
                        }
                        break;
                    default:
                        {
                            str = "";
                        }
                        break;

                }
            }
            catch (Exception ex)
            {
                str = "";
            }
            return str;

        }
        public void HoanVi(ref DateTime DateTime1, ref DateTime DateTime2)
        {
            DateTime DateTimeTemp = new DateTime();
            if (DateTime1 > DateTime2)
            {
                DateTimeTemp = DateTime1;
                DateTime1 = DateTime2;
                DateTime2 = DateTimeTemp;
            }
        }
        public static string LocSo(decimal So)
        {
            string str = So.ToString();
            if (decimal.Parse(str) > 0)
            {
                str = "";
            }
            return str;

        }


    }
}
