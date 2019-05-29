using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.IO;
using SD = System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

public class clsIO
{
    String path = HttpContext.Current.Request.PhysicalApplicationPath + "UF\\";

    public clsIO()
    {
        // TODO: Add constructor logic here
    }

    public string fileExit(string str, int iStr)
    {
        if (System.IO.File.Exists(path + iStr.ToString() + "_" + str) == true)
        {
            str = fileExit(str, iStr + 1);
        }
        else
        {
            str = iStr.ToString() + "_" + str;
        }
        return str;
    }

    public Boolean cheakFormat(string FileExtension)
    {
        Boolean FileOK = false;
        String[] allowedExtensions = { ".png", ".jpeg", ".jpg", ".gif" };
        for (int i = 0; i < allowedExtensions.Length; i++)
        {
            if (FileExtension == allowedExtensions[i])
            {
                FileOK = true;
            }
        }
        return FileOK;
    }

    public string cropImage(string ImageName, int Width, int Height, int X, int Y)
    {
        string SaveTo = "";
        byte[] CropImage = Crop(path + ImageName, Width, Height, X, Y);
        using (MemoryStream ms = new MemoryStream(CropImage, 0, CropImage.Length))
        {
            ms.Write(CropImage, 0, CropImage.Length);
            using (SD.Image CroppedImage = SD.Image.FromStream(ms, true))
            {
                SaveTo = path + ImageName;
                CroppedImage.Save(SaveTo, CroppedImage.RawFormat);
            }
        }
        return SaveTo;
    }

    public static byte[] Crop(string Img, int Width, int Height, int X, int Y)
    {
        try
        {
            using (SD.Image OriginalImage = SD.Image.FromFile(Img))
            {
                using (SD.Bitmap bmp = new SD.Bitmap(Width, Height))
                {
                    bmp.SetResolution(OriginalImage.HorizontalResolution, OriginalImage.VerticalResolution);
                    using (SD.Graphics Graphic = SD.Graphics.FromImage(bmp))
                    {
                        Graphic.SmoothingMode = SmoothingMode.AntiAlias;
                        Graphic.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        Graphic.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        Graphic.DrawImage(OriginalImage, new SD.Rectangle(0, 0, Width, Height), X, Y, Width, Height, SD.GraphicsUnit.Pixel);
                        MemoryStream ms = new MemoryStream();
                        bmp.Save(ms, OriginalImage.RawFormat);
                        return ms.GetBuffer();
                    }
                }
            }
        }
        catch (Exception Ex)
        {
            throw (Ex);
        }
    }

    public string uploadPhoto(System.Web.UI.WebControls.FileUpload fu, string PeStr, string regNo, Label lblErrph)
    {
        string strEx;
        string str = "";
        str = fu.FileName;
        if (str != "")
        {
            
                try
                {
                    str = regNo + PeStr;
                    str = fileExit(str, 0);
                    fu.PostedFile.SaveAs(path + str);
                    //cropImage(str, 70, 80, 0, 0);
                    //str = path + str;
                    fu.Visible = false;
                }
                catch (Exception ex)
                {
                    lblErrph.Text = "File could not be uploaded." + ex.ToString();
                }
           
        }
        return str;
    }
}
