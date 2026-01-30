using ClassLibrary2;

namespace TestProject1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void Geo_Calculator_Return()
        {
            double lat1 = 55.45;
            double lon1 = 37.37;
            double lat2 = 48.85;
            double lon2 = 2.35;

            double distance = ClassLibrary2.GeoCalculator.CalculateDistance(lat1, lon1, lat2, lon2);
            Assert.AreEqual(2486.0, Math.Round(distance),30);
        }

        [TestMethod]
        public void Normalazi_Azimuth_Return()
        {
            double azimuth = 400.0;
            double normalizedAzimuth = ClassLibrary2.GeoCalculator.NormalizeAzimuth(azimuth);
            Assert.AreEqual(40.0, normalizedAzimuth, 0.01);
        }

        [TestMethod]
        public void Are_Antipodal_Points()
        {
            double lat1 = 34.0522;
            double lon1 = -118.2437;
            double lat2 = -34.0522;
            double lon2 = 61.7563;
            double distance = ClassLibrary2.GeoCalculator.CalculateDistance(lat1, lon1, lat2, lon2);
            Assert.AreEqual(20015.0, Math.Round(distance), 30);
        }

        [TestMethod]
        public void Azimuth_For_Same_Points_Returns_None()
        {
            double lat1 = 55.45;
            double lon1 = 55.45;
            double lat2 = 55.45;
            double lon2 = 55.45;

            double? az = ClassLibrary2.GeoCalculator.CalculateAzimuth(lat1, lon1, lat2, lon2);

            Assert.IsNull(az);
        }

        [TestMethod]
        public void Azimuth_From_North_Pole_Returns_180()
        {
            double lat1 = 90.0;
            double lon1 = 0.0;
            double lat2 = 40.0;
            double lon2 = 10.0;

            double? az = ClassLibrary2.GeoCalculator.CalculateAzimuth(lat1, lon1, lat2, lon2);

            Assert.AreEqual(180.0, az);
        }

        [TestMethod]
        public void Azimuth_Two_North_Pole_Points()
        {
            double? az = GeoCalculator.CalculateAzimuth(90.0, 0.0, 90.0, 50.0);
            Assert.IsNull(az);
        }

        [TestMethod]
        public void Azimuth_Two_South_Pole_Points()
        {
            double? az = GeoCalculator.CalculateAzimuth(-90.0, 0.0, -90.0, 120.0);
            Assert.IsNull(az);
        }

        [TestMethod]
        public void Azimuth_Equator_East()
        {
            double? az = GeoCalculator.CalculateAzimuth(0.0, 10.0, 0.0, 20.0);
            Assert.AreEqual(90.0, az);
        }

        [TestMethod]
        public void Azimuth_Equator_West()
        {
            double? az = GeoCalculator.CalculateAzimuth(0.0, 20.0, 0.0, 10.0);
            Assert.AreEqual(270.0, az);
        }
    }
}
