namespace ClassLibrary2
{
    public class GeoCalculator
    {
        public void Main()
        {
            // Пример вызова методов
            double distance = CalculateDistance(55.45, 37.37, 48.85, 2.35);
            double? az = CalculateAzimuth(55.45, 37.37, 48.85, 2.35);
        }

        // Метод вычисляет расстояние между двумя точками на сфере (формула Haversine)
        public static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            double R = 6371; // Радиус Земли в километрах

            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        // Преобразование градусов в радианы
        private static double ToRadians(double angle)
        {
            return angle * Math.PI / 180.0;
        }

        // Нормализация угла в диапазон 0–359
        public static double NormalizeAzimuth(double? azimuth)
        {
            if (azimuth == null)
                return -1;

            double value = azimuth.Value;

            if (double.IsNaN(value) || double.IsInfinity(value))
                return -1;

            int angle = (int)value;

            while (angle < 0)
                angle += 360;

            while (angle >= 360)
                angle -= 360;

            return angle;
        }
            
        // Метод вычисляет азимут (направление от первой точки ко второй)
        public static double? CalculateAzimuth(double lat1, double lon1, double lat2, double lon2)
        {
            // 1. Если точки совпадают → азимут не определён
            if (lat1 == lat2 && lon1 == lon2)
                return null;

            // 2. Если обе точки на Северном полюсе → азимут не определён
            if (lat1 == 90.0 && lat2 == 90.0)
                return null;

            // 3. Если обе точки на Южном полюсе → азимут не определён
            if (lat1 == -90.0 && lat2 == -90.0)
                return null;

            // 4. Если первая точка на Северном полюсе → всегда 180° (юг)
            if (lat1 == 90.0)
                return 180.0;

            // 5. Если первая точка на Южном полюсе → всегда 0° (север)
            if (lat1 == -90.0)
                return 0.0;

            // 6. Если обе точки на экваторе
            if (lat1 == 0.0 && lat2 == 0.0)
            {
                if (lon2 > lon1)
                    return 90.0;  // восток
                if (lon2 < lon1)
                    return 270.0; // запад
            }

            // 7. Переводим координаты в радианы
            double lat1Rad = ToRadians(lat1);
            double lat2Rad = ToRadians(lat2);
            double dLonRad = ToRadians(lon2 - lon1);

            // 8. Формула для начального азимута (от точки 1 к точке 2)
            double y = Math.Sin(dLonRad) * Math.Cos(lat2Rad);
            double x = Math.Cos(lat1Rad) * Math.Sin(lat2Rad) -
                       Math.Sin(lat1Rad) * Math.Cos(lat2Rad) * Math.Cos(dLonRad);

            double azimuthRad = Math.Atan2(y, x);               // радианы
            double azimuthDeg = azimuthRad * (180.0 / Math.PI); // градусы

            // 9. Нормализуем угол в диапазон 0–359°
            return NormalizeAzimuth(azimuthDeg);
        }
    }
}
