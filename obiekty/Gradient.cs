using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
namespace ReImagine.Obiekty
{
    public struct Gradient()
    {
        public Vector3 Faza { get; set; }
        public Vector3 Częstotliowść { get; set; }
        public int C { get; set; }
        public int D { get; set; }

        public Gradient(Vector3 Faza, Vector3 Częstotliowść, int C, int D) : this()
        {
            this.Faza = Faza;
            this.Częstotliowść = Częstotliowść;
            this.C = C;
            this.D = D;
        }
    }
}
