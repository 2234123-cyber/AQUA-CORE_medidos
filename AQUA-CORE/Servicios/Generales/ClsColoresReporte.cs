using iText.Kernel.Colors;
using System.Collections.Generic;
using Color = System.Drawing.Color;
using System.Drawing;


namespace SIAAPI.Reportes
{
    public class ClsColoresReporte
    {
        public int Red { get; private set; }
        public int Green { get; private set; }
        public int Blue { get; private set; }
        public string NombreColor { get; private set; }
        public string TonoColor { get; private set; }
        // Diccionario estático que mapea nombres de colores a sus valores RGB
        private static readonly Dictionary<string, (int r, int g, int b)> coloresDict = new()
        {
            { "Cafe", (29, 50, 70) },
            { "Morado claro", (100, 0, 41) },
            { "Azul", (0, 0, 255) },
            { "Azul oscuro", (0, 0, 139) },
            { "Marron dorado", (184, 134, 11) },
            { "Rojo", (255, 0, 0) },
            { "Negro", (0, 0, 0) },
            { "Blanco", (255, 255, 255) },
            { "Lime", (0, 255, 0) },
            { "Maroon", (128, 0, 0) },
            { "Dark Red", (139, 0, 0) },
            { "Brown", (165, 42, 42) },
            { "Firebrick", (178, 34, 34) },
            { "Crimson", (220, 20, 60) },
            { "Tomato", (255, 99, 71) },
            { "Coral", (255, 127, 80) },
            { "Indian Red", (205, 92, 92) },
            { "Light Coral", (240, 128, 128) },
            { "Dark Salmon", (233, 150, 122) },
            { "Salmon", (250, 128, 114) },
            { "Light Salmon", (255, 160, 122) },
            { "Orange Red", (255, 69, 0) },
            { "Dark Orange", (255, 140, 0) },
            { "Orange", (255, 165, 0) },
            { "Gold", (255, 215, 0) },
            { "Dark Golden Rod", (184, 134, 11) },
            { "Golden Rod", (218, 165, 32) },
            { "Pale Golden Rod", (238, 232, 170) },
            { "Dark Khaki", (189, 183, 107) },
            { "Khaki", (240, 230, 140) },
            { "Olive", (128, 128, 0) },
            { "Yellow", (255, 255, 0) },
            { "Yellow Green", (154, 205, 50) },
            { "Dark Olive Green", (85, 107, 47) },
            { "Olive Drab", (107, 142, 35) },
            { "Lawn Green", (124, 252, 0) },
            { "Chartreuse", (127, 255, 0) },
            { "Green Yellow", (173, 255, 47) },
            { "Dark Green", (0, 100, 0) },
            { "Green", (0, 128, 0) },
            { "Forest Green", (34, 139, 34) },
            { "Lime Green", (50, 205, 50) },
            { "Light Green", (144, 238, 144) },
            { "Pale Green", (152, 251, 152) },
            { "Dark Sea Green", (143, 188, 143) },
            { "Medium Spring Green", (0, 250, 154) },
            { "Spring Green", (0, 255, 127) },
            { "Sea Green", (46, 139, 87) },
            { "Medium Aqua Marine", (102, 205, 170) },
            { "Medium Sea Green", (60, 179, 113) },
            { "Light Sea Green", (32, 178, 170) },
            { "Dark Slate Gray", (47, 79, 79) },
            { "Teal", (0, 128, 128) },
            { "Dark Cyan", (0, 139, 139) },
            { "Aqua", (0, 255, 255) },
            { "Cyan", (0, 255, 255) },
            { "Light Cyan", (224, 255, 255) },
            { "Dark Turquoise", (0, 206, 209) },
            { "Turquoise", (64, 224, 208) },
            { "Medium Turquoise", (72, 209, 204) },
            { "Pale Turquoise", (175, 238, 238) },
            { "Aqua Marine", (127, 255, 212) },
            { "Powder Blue", (176, 224, 230) },
            { "Cadet Blue", (95, 158, 160) },
            { "Steel Blue", (70, 130, 180) },
            { "Corn Flower Blue", (100, 149, 237) },
            { "Deep Sky Blue", (0, 191, 255) },
            { "Dodger Blue", (30, 144, 255) },
            { "Light Blue", (173, 216, 230) },
            { "Sky Blue", (135, 206, 235) },
            { "Light Sky Blue", (135, 206, 250) },
            { "Midnight Blue", (25, 25, 112) },
            { "Navy", (0, 0, 128) },
            { "Dark Blue", (0, 0, 139) },
            { "Medium Blue", (0, 0, 205) },
            { "Blue", (0, 0, 255) },
            { "Royal Blue", (65, 105, 225) },
            { "Blue Violet", (138, 43, 226) },
            { "Indigo", (75, 0, 130) },
            { "Dark Slate Blue", (72, 61, 139) },
            { "Slate Blue", (106, 90, 205) },
            { "Medium Slate Blue", (123, 104, 238) },
            { "Medium Purple", (147, 112, 219) },
            { "Dark Magenta", (139, 0, 139) },
            { "Dark Violet", (148, 0, 211) },
            { "Dark Orchid", (153, 50, 204) },
            { "Medium Orchid", (186, 85, 211) },
            { "Purple", (128, 0, 128) },
            { "Thistle", (216, 191, 216) },
            { "Plum", (221, 160, 221) },
            { "Violet", (238, 130, 238) },
            { "Fuchsia", (255, 0, 255) },
            { "Orchid", (218, 112, 214) },
            { "Medium Violet Red", (199, 21, 133) },
            { "Pale Violet Red", (219, 112, 147) },
            { "Deep Pink", (255, 20, 147) },
            { "Hot Pink", (255, 105, 180) },
            { "Light Pink", (255, 182, 193) },
            { "Pink", (255, 192, 203) },
            { "Antique White", (250, 235, 215) },
            { "Beige", (245, 245, 220) },
            { "Bisque", (255, 228, 196) },
            { "Blanched Almond", (255, 235, 205) },
            { "Wheat", (245, 222, 179) },
            { "Corn Silk", (255, 248, 220) },
            { "Lemon Chiffon", (255, 250, 205) },
            { "Light Golden Rod Yellow", (250, 250, 210) },
            { "Light Yellow", (255, 255, 224) },
            { "Saddle Brown", (139, 69, 19) },
            { "Sienna", (160, 82, 45) },
            { "Chocolate", (210, 105, 30) },
            { "Peru", (205, 133, 63) },
            { "Sandy Brown", (244, 164, 96) },
            { "Burly Wood", (222, 184, 135) },
            { "Tan", (210, 180, 140) },
            { "Rosy Brown", (188, 143, 143) },
            { "Moccasin", (255, 228, 181) },
            { "Navajo White", (255, 222, 173) },
            { "Peach Puff", (255, 218, 185) },
            { "Misty Rose", (255, 228, 225) },
            { "Lavender Blush", (255, 240, 245) },
            { "Linen", (250, 240, 230) },
            { "Old Lace", (253, 245, 230) },
            { "Papaya Whip", (255, 239, 213) },
            { "Sea Shell", (255, 245, 238) },
            { "Mint Cream", (245, 255, 250) },
            { "Slate Gray", (112, 128, 144) },
            { "Light Slate Gray", (119, 136, 153) },
            { "Light Steel Blue", (176, 196, 222) },
            { "Lavender", (230, 230, 250) },
            { "Floral White", (255, 250, 240) },
            { "Alice Blue", (240, 248, 255) },
            { "Ghost White", (248, 248, 255) },
            { "Honeydew", (240, 255, 240) },
            { "Ivory", (255, 255, 240) },
            { "Azure", (240, 255, 255) },
            { "Snow", (255, 250, 250) },
            { "Dim Gray", (105, 105, 105) },
            { "Gray", (128, 128, 128) },
            { "Dark Gray", (169, 169, 169) },
            { "Silver", (192, 192, 192) },
            { "Light Gray", (211, 211, 211) },
            { "Gainsboro", (220, 220, 220) },
            { "White Smoke", (245, 245, 245) }
        };


        // Constructor que toma el nombre del color
        public ClsColoresReporte(string colorName)
        {
            if (coloresDict.TryGetValue(colorName, out var rgb))
            {
                Red = rgb.r;
                Green = rgb.g;
                Blue = rgb.b;
                NombreColor = colorName;
                TonoColor = GetColorHex();
            }
            else
            {
                // Maneja el caso en que el color no esté en el diccionario
                NombreColor = "Desconocido";
                Red = 0; // Color por defecto
                Green = 0;
                Blue = 0;
                TonoColor = GetColorHex();
            }
        }

        // Método para obtener el código hexadecimal del color
        public string GetColorHex()
        {
            return $"#{Red:X2}{Green:X2}{Blue:X2}";
        }

            if (_color == "crimson")
            {
                color = new DeviceRgb(220, 20, 60);
            }

            if (_color == "red")
            {
                color = new DeviceRgb(255, 0, 0);
            }

            if (_color == "tomato")
            {
                color = new DeviceRgb(255, 99, 71);
            }

            if (_color == "coral")
            {
                color = new DeviceRgb(255, 127, 80);
            }

            if (_color == "indian red")
            {
                color = new DeviceRgb(205, 92, 92);
            }

            if (_color == "light coral")
            {
                color = new DeviceRgb(240, 128, 128);
            }

            if (_color == "dark salmon")
            {
                color = new DeviceRgb(233, 150, 122);
            }
            if (_color == "salmon")
            {
                color = new DeviceRgb(250, 128, 114);
            }

            if (_color == "light salmon")
            {
                color = new DeviceRgb(255, 160, 122);
            }

            if (_color == "orange red")
            {
                color = new DeviceRgb(255, 69, 0);
            }

            if (_color == "dark orange")
            {
                color = new DeviceRgb(255, 140, 0);
            }

            if (_color == "orange")
            {
                color = new DeviceRgb(255, 165, 0);
            }

            if (_color == "gold")
            {
                color = new DeviceRgb(255, 215, 0);
            }

            if (_color == "dark golden rod")
            {
                color = new DeviceRgb(184, 134, 11);
            }

            if (_color == "golden rod")
            {
                color = new DeviceRgb(218, 165, 32);
            }

            if (_color == "pale golden rod")
            {
                color = new DeviceRgb(238, 232, 170);
            }

            if (_color == "dark khaki")
            {
                color = new DeviceRgb(189, 183, 107);
            }

            if (_color == "khaki")
            {
                color = new DeviceRgb(240, 230, 140);
            }

            if (_color == "olive")
            {
                color = new DeviceRgb(128, 128, 0);
            }

            if (_color == "yellow")
            {
                color = new DeviceRgb(255, 255, 0);
            }

            if (_color == "yellow green")
            {
                color = new DeviceRgb(154, 205, 50);
            }

            if (_color == "dark olive green")
            {
                color = new DeviceRgb(85, 107, 47);
            }

            if (_color == "olive drab")
            {
                color = new DeviceRgb(107, 142, 35);
            }
            if (_color == "lawn green")
            {
                color = new DeviceRgb(124, 252, 0);
            }

            if (_color == "chart reuse")
            {
                color = new DeviceRgb(127, 255, 0);
            }

            if (_color == "green yellow")
            {
                color = new DeviceRgb(173, 255, 47);
            }

            if (_color == "dark green")
            {
                color = new DeviceRgb(0, 100, 0);
            }

            if (_color == "green")
            {
                color = new DeviceRgb(0, 128, 0);
            }

            if (_color == "forest green")
            {
                color = new DeviceRgb(34, 139, 34);
            }

            if (_color == "lime green")
            {
                color = new DeviceRgb(50, 205, 50);
            }

            if (_color == "light green")
            {
                color = new DeviceRgb(144, 238, 144);
            }

            if (_color == "pale green")
            {
                color = new DeviceRgb(152, 251, 152);
            }

            if (_color == "dark sea green")
            {
                color = new DeviceRgb(143, 188, 143);
            }

            if (_color == "medium spring green")
            {
                color = new DeviceRgb(0, 250, 154);
            }

            if (_color == "spring green")
            {
                color = new DeviceRgb(0, 255, 127);
            }

            if (_color == "sea green")
            {
                color = new DeviceRgb(46, 139, 87);
            }

            if (_color == "medium aqua marine")
            {
                color = new DeviceRgb(102, 205, 170);
            }

            if (_color == "medium sea green")
            {
                color = new DeviceRgb(60, 179, 113);
            }
            if (_color == "light sea green")
            {
                color = new DeviceRgb(32, 178, 170);
            }

            if (_color == "dark slate gray")
            {
                color = new DeviceRgb(47, 79, 79);
            }

            if (_color == "teal")
            {
                color = new DeviceRgb(0, 128, 128);
            }

            if (_color == "dark cyan")
            {
                color = new DeviceRgb(0, 139, 139);
            }

            if (_color == "aqua")
            {
                color = new DeviceRgb(0, 255, 255);
            }

            if (_color == "cyan")
            {
                color = new DeviceRgb(0, 255, 255);
            }

            if (_color == "light cyan")
            {
                color = new DeviceRgb(224, 255, 255);
            }

            if (_color == "dark turquoise")
            {
                color = new DeviceRgb(0, 206, 209);
            }
            if (_color == "turquoise")
            {
                color = new DeviceRgb(64, 224, 208);
            }
            if (_color == "medium turquoise")
            {
                color = new DeviceRgb(72, 209, 204);
            }
            if (_color == "pale turquoise")
            {
                color = new DeviceRgb(175, 238, 238);
            }
            if (_color == "aqua marine")
            {
                color = new DeviceRgb(127, 255, 212);
            }
            if (_color == "powder blue")
            {
                color = new DeviceRgb(176, 224, 230);
            }
            if (_color == "cadet blue")
            {
                color = new DeviceRgb(95, 158, 160);
            }
            if (_color == "steel blue")
            {
                color = new DeviceRgb(70, 130, 180);
            }
            if (_color == "corn flower blue")
            {
                color = new DeviceRgb(100, 149, 237);
            }
            if (_color == "deep sky blue")
            {
                color = new DeviceRgb(0, 191, 255);
            }
            if (_color == "dodger blue")
            {
                color = new DeviceRgb(30, 144, 255);
            }
            if (_color == "light blue")
            {
                color = new DeviceRgb(173, 216, 230);
            }
            if (_color == "sky blue")
            {
                color = new DeviceRgb(135, 206, 235);
            }
            if (_color == "light sky blue")
            {
                color = new DeviceRgb(135, 206, 250);
            }
            if (_color == "midnight blue")
            {
                color = new DeviceRgb(25, 25, 112);
            }
            if (_color == "navy")
            {
                color = new DeviceRgb(0, 0, 128);
            }
            if (_color == "dark blue")
            {
                color = new DeviceRgb(0, 0, 139);
            }
            if (_color == "medium blue")
            {
                color = new DeviceRgb(0, 0, 205);
            }
            if (_color == "blue")
            {
                color = new DeviceRgb(0, 0, 255);
            }
            if (_color == "royal blue")
            {
                color = new DeviceRgb(65, 105, 225);
            }
            if (_color == "blue violet")
            {
                color = new DeviceRgb(138, 43, 226);
            }
            if (_color == "indigo")
            {
                color = new DeviceRgb(75, 0, 130);
            }
            if (_color == "dark slate blue")
            {
                color = new DeviceRgb(72, 61, 139);
            }
            if (_color == "slate blue")
            {
                color = new DeviceRgb(106, 90, 205);
            }
            if (_color == "medium slate blue")
            {
                color = new DeviceRgb(123, 104, 238);
            }
            if (_color == "medium purple")
            {
                color = new DeviceRgb(147, 112, 219);
            }
           
            if (_color == "dark magenta")
            {
                color = new DeviceRgb(139, 0, 139);
            }
            if (_color == "dark violet")
            {
                color = new DeviceRgb(148, 0, 211);
            }
            if (_color == "dark orchid")
            {
                color = new DeviceRgb(153, 50, 204);
            }
            if (_color == "medium orchid")
            {
                color = new DeviceRgb(186, 85, 211);
            }
            if (_color == "purple")
            {
                color = new DeviceRgb(128, 0, 128);
            }
            if (_color == "thistle")
            {
                color = new DeviceRgb(216, 191, 216);
            }
            if (_color == "plum")
            {
                color = new DeviceRgb(221, 160, 221);
            }
            if (_color == "violet")
            {
                color = new DeviceRgb(238, 130, 238);
            }
            if (_color == "fuchsia")
            {
                color = new DeviceRgb(255, 0, 255);
            }
            if (_color == "orchid")
            {
                color = new DeviceRgb(218, 112, 214);
            }
            if (_color == "medium violet red")
            {
                color = new DeviceRgb(199, 21, 133);
            }
            if (_color == "pale violet red")
            {
                color = new DeviceRgb(219, 112, 147);
            }
            if (_color == "deep pink")
            {
                color = new DeviceRgb(255, 20, 147);
            }
            if (_color == "hot pink")
            {
                color = new DeviceRgb(255, 105, 180);
            }
            if (_color == "light pink")
            {
                color = new DeviceRgb(255, 182, 193);
            }
            if (_color == "pink")
            {
                color = new DeviceRgb(255, 192, 203);
            }
            if (_color == "antique white")
            {
                color = new DeviceRgb(250, 235, 215);
            }
            if (_color == "beige")
            {
                color = new DeviceRgb(245, 245, 220);
            }
            
            if (_color == "bisque")
            {
                color = new DeviceRgb(255, 228, 196);
            }
            if (_color == "blanched almond")
            {
                color = new DeviceRgb(255, 235, 205);
               
            }
            if (_color == "wheat")
            {
                color = new DeviceRgb(245, 222, 179);
            }
            if (_color == "corn silk")
            {
                color = new DeviceRgb(255, 248, 220);
            }
            if (_color == "lemon chiffon")
            {
                color = new DeviceRgb(255, 250, 205);
            }
            if (_color == "light golden rod yellow")
            {
                color = new DeviceRgb(250, 250, 210);
            }
            if (_color == "light yellow")
            {
                color = new DeviceRgb(255, 255, 224);
            }
            if (_color == "saddle brown")
            {
                color = new DeviceRgb(139, 69, 19);
            }
            if (_color == "sienna")
            {
                color = new DeviceRgb(160, 82, 45);
            }
            if (_color == "chocolate")
            {
                color = new DeviceRgb(210, 105, 30);
            }
            if (_color == "peru")
            {
                color = new DeviceRgb(205, 133, 63);
            }
            if (_color == "sandy brown")
            {
                color = new DeviceRgb(244, 164, 96);
            }
            if (_color == "burly wood")
            {
                color = new DeviceRgb(222, 184, 135);
            }
            if (_color == "tan")
            {
                color = new DeviceRgb(210, 180, 140);
            }
            if (_color == "rosy brown")
            {
                color = new DeviceRgb(188, 143, 143);
            }
            if (_color == "moccasin")
            {
                color = new DeviceRgb(255, 228, 181);
            }
            if (_color == "navajo white")
            {
                color = new DeviceRgb(255, 222, 173);
            }
            if (_color == "peach puff")
            {
                color = new DeviceRgb(255, 218, 185);
            }
            if (_color == "misty rose")
            {
                color = new DeviceRgb(255, 228, 225);
            }
            if (_color == "lavender blush")
            {
                color = new DeviceRgb(255, 240, 245);
            }
            if (_color == "linen")
            {
                color = new DeviceRgb(250, 240, 230);
            }
            if (_color == "old lace")
            {
                color = new DeviceRgb(253, 245, 230);
            }
            if (_color == "papaya whip")
            {
                color = new DeviceRgb(255, 239, 213);
            }
            if (_color == "sea shell")
            {
                color = new DeviceRgb(255, 245, 238);
            }
            if (_color == "mint cream")
            {
                color = new DeviceRgb(245, 255, 250);
            }
            if (_color == "slate gray")
            {
                color = new DeviceRgb(112, 128, 144);
            }
            if (_color == "light slate gray")
            {
                color = new DeviceRgb(119, 136, 153);
            }
            if (_color == "light steel blue")
            {
                color = new DeviceRgb(176, 196, 222);
            }
            if (_color == "lavender")
            {
                color = new DeviceRgb(230, 230, 250);
            }
            if (_color == "floral white")
            {
                color = new DeviceRgb(255, 250, 240);
            }
            if (_color == "alice blue")
            {
                color = new DeviceRgb(240, 248, 255);
            }
            if (_color == "ghost white")
            {
                color = new DeviceRgb(248, 248, 255);
            }
            if (_color == "honeydew")
            {
                color = new DeviceRgb(240, 255, 240);
            }
            if (_color == "ivory")
            {
                color = new DeviceRgb(255, 255, 240);
            }
            if (_color == "azure")
            {
                color = new DeviceRgb(240, 255, 255);
            }
            if (_color == "snow")
            {
                color = new DeviceRgb(255, 250, 250);
            }
            if (_color == "dim gray")
            {
                color = new DeviceRgb(105, 105, 105);
            }
            if (_color == "gray")
            {
                color = new DeviceRgb(128, 128, 128);
            }
            if (_color == "dark gray ")
            {
                color = new DeviceRgb(169, 169, 169);
            }
            if (_color == "silver")
            {
                color = new DeviceRgb(192, 192, 192);
            }
            if (_color == "light gray")
            {
                color = new DeviceRgb(211, 211, 211);
            }
            if (_color == "gainsboro")
            {
                color = new DeviceRgb(220, 220, 220);
            }
            if (_color == "white smoke")
            {
                color = new DeviceRgb(245, 245, 245);
            }


            colores.Add("Cafe");
            colores.Add("Morado claro");
            colores.Add("Azul");
            colores.Add("Azul oscuro");
            colores.Add("Marron dorado");
            colores.Add("Rojo");
            colores.Add("Negro");
            colores.Add("Blanco");
            colores.Add("Lime");
            colores.Add("maroon");
            colores.Add("dark red");
            colores.Add("brown");
            colores.Add("firebrick");
            colores.Add("crimson");
            colores.Add("red");
            colores.Add("tomato");
            colores.Add("coral");
            colores.Add("indian red");
            colores.Add("light coral");
            colores.Add("dark salmon");
            colores.Add("salmon");
            colores.Add("light salmon");
            colores.Add("orange red");
            colores.Add("dark orange");
            colores.Add("orange");
            colores.Add("gold");
            colores.Add("dark golden rod");
            colores.Add("golden rod");
            colores.Add("pale golden rod");
            colores.Add("dark khak");
            colores.Add("khaki");
            colores.Add("olive");
            colores.Add("yellow");
            colores.Add("yellow green");
            colores.Add("dark olive green");
            colores.Add("olive drab");
            colores.Add("lawn green");
            colores.Add("chart reuse");
            colores.Add("green yellow");
            colores.Add("dark green");
            colores.Add("green");
            colores.Add("forest green");
            colores.Add("lime green");
            colores.Add("light green");
            colores.Add("pale green");
            colores.Add("dark sea green");
            colores.Add("medium spring green");
            colores.Add("spring green");
            colores.Add("sea green");
            colores.Add("medium aqua marine");
            colores.Add("medium sea green");
            colores.Add("light sea green");
            colores.Add("dark slate gray");
            colores.Add("teal");
            colores.Add("dark cyan");
            colores.Add("aqua");
            colores.Add("cyan");
            colores.Add("light cyan");
            colores.Add("dark turquoise");
            colores.Add("turquoise");
            colores.Add("medium turquoise");
            colores.Add("pale turquoise");
            colores.Add("aqua marine");
            colores.Add("powder blue");
            colores.Add("cadet blue");
            colores.Add("steel blue");
            colores.Add("corn flower blue");
            colores.Add("deep sky blue");
            colores.Add("dodger blue");
            colores.Add("light blue");
            colores.Add("sky blue");
            colores.Add("light sky blue");
            colores.Add("midnight blue");
            colores.Add("navy");
            colores.Add("dark blue");
            colores.Add("medium blue");
            colores.Add("blue");
            colores.Add("royal blue");
            colores.Add("blue violet");
            colores.Add("indigo");
            colores.Add("dark slate blue");
            colores.Add("slate blue");
            colores.Add("medium slate blue");
            colores.Add("medium purple");
            colores.Add("dark magenta");
            colores.Add("dark violet");
            colores.Add("dark orchid");
            colores.Add("medium orchid");
            colores.Add("purple");
            colores.Add("thistle");
            colores.Add("plum");
            colores.Add("violet");
            colores.Add("fuchsia");
            colores.Add("orchid");
            colores.Add("medium violet red");
            colores.Add("pale violet red");
            colores.Add("deep pink");
            colores.Add("hot pink");
            colores.Add("light pink");
            colores.Add("pink");
            colores.Add("antique white");
            colores.Add("beige");
            colores.Add("bisque");
            colores.Add("blanched almond");
            colores.Add("wheat");
            colores.Add("corn silk");
            colores.Add("lemon chiffon");
            colores.Add("light golden rod yellow");
            colores.Add("light yellow");
            colores.Add("saddle brown");
            colores.Add("sienna");
            colores.Add("chocolate");
            colores.Add("peru");
            colores.Add("sandy brown");
            colores.Add("burly wood");
            colores.Add("tan");
            colores.Add("rosy brown");
            colores.Add("moccasin");
            colores.Add("navajo white");
            colores.Add("peach puff");
            colores.Add("misty rose");
            colores.Add("lavender blush");
            colores.Add("linen");
            colores.Add("old lace");
            colores.Add("papaya whip");
            colores.Add("sea shell");
            colores.Add("mint cream");
            colores.Add("slate gray");
            colores.Add("light slate gray");
            colores.Add("light steel blue");
            colores.Add("lavender");
            colores.Add("floral white");
            colores.Add("alice blue");
            colores.Add("ghost white");
            colores.Add("honeydew");
            colores.Add("ivory");
            colores.Add("azure");
            colores.Add("snow");
            colores.Add("dim gray");
            colores.Add("gray");
            colores.Add("dark gray");
            colores.Add("silver");
            colores.Add("light gray");
            colores.Add("gainsboro");
            colores.Add("white smoke");
 

        }

        public ClsColoresReporte(Color _color)
        {

          

            color = new DeviceRgb(_color.R, _color.G, _color.B);



        }
      
    }
}
