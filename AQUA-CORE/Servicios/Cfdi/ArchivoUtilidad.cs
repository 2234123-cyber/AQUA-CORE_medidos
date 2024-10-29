using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;


namespace AQUA_CORE.Servicios.Cfdi
{
    public class ArchivoUtilidad
    {
        private readonly IWebHostEnvironment _env;

        public ArchivoUtilidad(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task EscribeEnArchivoAsync(string contenido, string rutaArchivo, bool sobrescribir = true)
        {
            // Obtiene la ruta completa del archivo en la carpeta "Xmlfacturas"
            string rutaCompleta = Path.Combine(_env.WebRootPath, "Xmlfacturas", rutaArchivo);

            // Crea el directorio "Xmlfacturas" si no existe
            Directory.CreateDirectory(Path.GetDirectoryName(rutaCompleta));

            // Si se desea sobrescribir el archivo, crea o sobrescribe el archivo; de lo contrario, agrega el contenido
            FileMode modo = sobrescribir ? FileMode.Create : FileMode.Append;

            using (FileStream fs = new FileStream(rutaCompleta, modo, FileAccess.Write, FileShare.None))
            {
                using (StreamWriter writer = new StreamWriter(fs))
                {
                    await writer.WriteAsync(contenido);
                }
            }
        }


        public static async Task AddTextAsync(FileStream fs, string value)
        {
            byte[] info = new UTF8Encoding(true).GetBytes(value);
            await fs.WriteAsync(info, 0, info.Length);
        }


    }

}
