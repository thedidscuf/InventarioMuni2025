using System.Drawing;

namespace InventarioMunicipal.Properties
{
    public static class Resources
    {
        // Íconos para el menú principal
        public static Image dashboard_icon => CreateDashboardIcon();
        public static Image productos_icon => CreateProductosIcon();
        public static Image departamentos_icon => CreateDepartamentosIcon();
        public static Image movimientos_icon => CreateMovimientosIcon();
        public static Image reportes_icon => CreateReportesIcon();
        public static Image configuracion_icon => CreateConfiguracionIcon();
        public static Image ayuda_icon => CreateAyudaIcon();
        public static Image salir_icon => CreateSalirIcon();

        // Íconos para la barra de herramientas
        public static Image add_icon => CreateAddIcon();
        public static Image edit_icon => CreateEditIcon();
        public static Image delete_icon => CreateDeleteIcon();
        public static Image export_icon => CreateExportIcon();
        public static Image refresh_icon => CreateRefreshIcon();
        public static Image search_icon => CreateSearchIcon();

        private static Image CreateDashboardIcon()
        {
            var bitmap = new Bitmap(24, 24);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(Color.FromArgb(200, 200, 200)))
                {
                    // Tablero
                    g.FillRectangle(brush, 2, 6, 20, 12);
                    g.FillRectangle(brush, 6, 2, 12, 4);
                    g.FillRectangle(brush, 8, 18, 8, 4);
                    
                    // Indicadores
                    g.FillRectangle(brush, 4, 8, 3, 3);
                    g.FillRectangle(brush, 9, 8, 3, 6);
                    g.FillRectangle(brush, 14, 8, 3, 4);
                    g.FillRectangle(brush, 19, 8, 3, 5);
                }
            }
            return bitmap;
        }

        private static Image CreateProductosIcon()
        {
            var bitmap = new Bitmap(24, 24);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(Color.FromArgb(200, 200, 200)))
                {
                    // Caja
                    g.FillRectangle(brush, 4, 8, 16, 14);
                    g.FillRectangle(brush, 6, 6, 12, 4);
                    g.FillRectangle(brush, 8, 4, 8, 4);
                    
                    // Etiqueta
                    g.FillRectangle(brush, 6, 12, 12, 2);
                    g.FillRectangle(brush, 6, 16, 8, 2);
                }
            }
            return bitmap;
        }

        private static Image CreateDepartamentosIcon()
        {
            var bitmap = new Bitmap(24, 24);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(Color.FromArgb(200, 200, 200)))
                {
                    // Edificio
                    g.FillRectangle(brush, 6, 4, 12, 16);
                    
                    // Ventanas
                    g.FillRectangle(brush, 8, 6, 2, 2);
                    g.FillRectangle(brush, 12, 6, 2, 2);
                    g.FillRectangle(brush, 8, 10, 2, 2);
                    g.FillRectangle(brush, 12, 10, 2, 2);
                    g.FillRectangle(brush, 8, 14, 2, 2);
                    g.FillRectangle(brush, 12, 14, 2, 2);
                    
                    // Puerta
                    g.FillRectangle(brush, 10, 16, 4, 4);
                }
            }
            return bitmap;
        }

        private static Image CreateMovimientosIcon()
        {
            var bitmap = new Bitmap(24, 24);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(Color.FromArgb(200, 200, 200)))
                {
                    // Documento
                    g.FillRectangle(brush, 4, 2, 16, 20);
                    
                    // Líneas de texto
                    g.FillRectangle(brush, 6, 6, 12, 1);
                    g.FillRectangle(brush, 6, 9, 10, 1);
                    g.FillRectangle(brush, 6, 12, 8, 1);
                    g.FillRectangle(brush, 6, 15, 12, 1);
                }
            }
            return bitmap;
        }

        private static Image CreateReportesIcon()
        {
            var bitmap = new Bitmap(24, 24);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(Color.FromArgb(200, 200, 200)))
                {
                    // Gráfico de barras
                    g.FillRectangle(brush, 4, 16, 3, 4);
                    g.FillRectangle(brush, 8, 12, 3, 8);
                    g.FillRectangle(brush, 12, 8, 3, 12);
                    g.FillRectangle(brush, 16, 10, 3, 10);
                    
                    // Base
                    g.FillRectangle(brush, 2, 20, 20, 2);
                }
            }
            return bitmap;
        }

        private static Image CreateConfiguracionIcon()
        {
            var bitmap = new Bitmap(24, 24);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(Color.FromArgb(200, 200, 200)))
                {
                    // Engrane
                    g.FillEllipse(brush, 8, 8, 8, 8);
                    
                    // Dientes
                    for (int i = 0; i < 8; i++)
                    {
                        double angle = i * 45 * Math.PI / 180;
                        int x = (int)(12 + Math.Cos(angle) * 10);
                        int y = (int)(12 + Math.Sin(angle) * 10);
                        g.FillRectangle(brush, x - 1, y - 1, 2, 2);
                    }
                }
            }
            return bitmap;
        }

        private static Image CreateAyudaIcon()
        {
            var bitmap = new Bitmap(24, 24);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(Color.FromArgb(200, 200, 200)))
                {
                    // Círculo
                    g.FillEllipse(brush, 4, 4, 16, 16);
                    
                    // Signo de interrogación
                    g.FillRectangle(brush, 11, 7, 2, 6);
                    g.FillEllipse(brush, 10, 14, 4, 4);
                }
            }
            return bitmap;
        }

        private static Image CreateSalirIcon()
        {
            var bitmap = new Bitmap(24, 24);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(Color.FromArgb(200, 200, 200)))
                {
                    // Puerta
                    g.FillRectangle(brush, 6, 4, 12, 16);
                    
                    // Flecha
                    g.FillRectangle(brush, 10, 8, 4, 2);
                    g.FillRectangle(brush, 10, 12, 4, 2);
                    g.FillRectangle(brush, 8, 10, 2, 2);
                    g.FillRectangle(brush, 10, 10, 2, 2);
                    g.FillRectangle(brush, 12, 10, 2, 2);
                }
            }
            return bitmap;
        }

        // Íconos de la barra de herramientas
        private static Image CreateAddIcon()
        {
            var bitmap = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(Color.White))
                {
                    // Círculo
                    g.FillEllipse(brush, 1, 1, 18, 18);
                    
                    // Más
                    g.FillRectangle(brush, 9, 5, 2, 10);
                    g.FillRectangle(brush, 5, 9, 10, 2);
                }
            }
            return bitmap;
        }

        private static Image CreateEditIcon()
        {
            var bitmap = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(Color.White))
                {
                    // Lápiz
                    g.FillRectangle(brush, 6, 4, 8, 12);
                    g.FillPolygon(brush, new Point[] { new Point(6, 4), new Point(10, 8), new Point(14, 4) });
                    g.FillPolygon(brush, new Point[] { new Point(6, 16), new Point(10, 12), new Point(14, 16) });
                }
            }
            return bitmap;
        }

        private static Image CreateDeleteIcon()
        {
            var bitmap = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(Color.White))
                {
                    // Contenedor
                    g.FillRectangle(brush, 4, 6, 12, 10);
                    g.FillRectangle(brush, 6, 4, 8, 2);
                    
                    // X
                    g.FillRectangle(brush, 7, 8, 6, 1);
                    g.FillRectangle(brush, 7, 10, 6, 1);
                    g.FillRectangle(brush, 7, 12, 6, 1);
                }
            }
            return bitmap;
        }

        private static Image CreateExportIcon()
        {
            var bitmap = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(Color.White))
                {
                    // Flecha hacia arriba
                    g.FillRectangle(brush, 9, 4, 2, 8);
                    g.FillPolygon(brush, new Point[] { new Point(6, 8), new Point(10, 4), new Point(14, 8) });
                    
                    // Línea base
                    g.FillRectangle(brush, 4, 14, 12, 2);
                }
            }
            return bitmap;
        }

        private static Image CreateRefreshIcon()
        {
            var bitmap = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(Color.White))
                {
                    // Círculo
                    g.DrawEllipse(new Pen(brush, 2), 4, 4, 12, 12);
                    
                    // Flecha
                    g.FillPolygon(brush, new Point[] { new Point(14, 6), new Point(16, 4), new Point(16, 8) });
                    g.FillRectangle(brush, 14, 6, 2, 2);
                }
            }
            return bitmap;
        }

        private static Image CreateSearchIcon()
        {
            var bitmap = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (var brush = new SolidBrush(Color.White))
                {
                    // Lupa
                    g.FillEllipse(brush, 4, 4, 8, 8);
                    g.DrawEllipse(new Pen(brush, 2), 4, 4, 8, 8);
                    g.FillRectangle(brush, 12, 12, 4, 2);
                    g.FillRectangle(brush, 14, 10, 2, 4);
                }
            }
            return bitmap;
        }
    }
}