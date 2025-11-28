using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Utils
{
    public class LocationUtil
    {
        public static Tuple<float, float> ConvertToObject(string location)
        {
            string[] locations = (location ?? "").Split(",");

            float x = 0;
            float y = 0;

            if (locations.Length > 0)
            {
                float.TryParse(locations[0], out x);
            }

            if (locations.Length > 1)
            {
                float.TryParse(locations[1], out y);
            }

            return new Tuple<float, float>(x, y);
        }

        public static List<Tuple<float, float>> ConvertToObjects(string location)
        {
            List<Tuple<float, float>> result = new List<Tuple<float, float>>();
            string[] locations = (location ?? "").Split(";");
            string[] location2s;

            float x = 0;
            float y = 0;

            for (int i = 0; i < locations.Length; i++)
            {
                x = 0;
                y = 0;
                location2s = (locations[i] ?? "").Split(",");

                if (location2s.Length > 0)
                {
                    float.TryParse(location2s[0], out x);
                }

                if (location2s.Length > 1)
                {
                    float.TryParse(location2s[1], out y);
                }

                result.Add(new Tuple<float, float>(x, y));
            }

            return result;
        }
    }
}
