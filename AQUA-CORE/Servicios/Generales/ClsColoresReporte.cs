
using iText.Kernel.Colors;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using Color = System.Drawing.Color;

namespace SIAAPI.Reportes
{
    public class ClsColoresReporte
    {
        public DeviceRgb color { get; set; }

        List<string> colores = new List<string>();

        public ClsColoresReporte(string _color)
        {
            if (_color == "Cafe")
            {
                color = new DeviceRgb( 29, 50, 70);
            }
            if (_color == "Morado claro")
            {
                color = new DeviceRgb( 100, 0, 41);
            }
            if (_color == "Azul")
            {
                Color tem = Color.Blue;

                color = new DeviceRgb(tem.R, tem.G, tem.B);

            }
            if (_color == "Azul oscuro")
            {
                Color tem = Color.DarkBlue;

                color = new DeviceRgb(tem.R, tem.G, tem.B);
            }
            if (_color == "Marron dorado")
            {
                color = new DeviceRgb(184, 134, 11);
            }
            if (_color == "Rojo")
            {
                color = new DeviceRgb(255, 0, 0);
            }

            if (_color == "Negro")
            {
                color = new DeviceRgb(0, 0, 0);
            }
            if (_color == "Blanco")
            {
                color = new DeviceRgb(255, 255, 255);
            }
            if (_color == "Lime")
            {
                color = new DeviceRgb(0, 255, 0);
            }

            colores.Add("Cafe");
           
        }

        public ClsColoresReporte(Color _color)
        {

          

            color = new DeviceRgb(_color.R, _color.G, _color.B);



        }
      
    }
}