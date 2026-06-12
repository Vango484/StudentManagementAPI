// Depozita e Studentëve - Klasë Statike për Ruajtjen e të Dhënave në Memorie

using StudentManagementAPI.Models;

namespace StudentManagementAPI.Services
{
    /// <summary>
    /// Klasë statike për menaxhimin e të dhënave të studentëve në memorie
    /// Ky shërbim përdor një List<T> për ruajtjen e të dhënave gjatë kohës së ekzekutimit
    /// </summary>
    public static class DepozitaStudentesh
    {
        // Lista statike për ruajtjen e studentëve
        private static List<Studenti> studentet = new List<Studenti>();
        
        // Ndihmës për gjetjen e ID-t më të lartë
        private static int idCounter = 0;

        /// <summary>
        /// Statik konstruktor - Inicializo të dhënat e mostres
        /// </summary>
        static DepozitaStudentesh()
        {
            // Shto disa studentë të mostres
            studentet.Add(new Studenti
            {
                Id = ++idCounter,
                Emri = "Ali Kelmendi",
                Email = "ali.kelmendi@example.com",
                Mosha = 20,
                Specialiteti = "Programim",
                DataRegjistrimit = DateTime.Now.AddMonths(-6)
            });

            studentet.Add(new Studenti
            {
                Id = ++idCounter,
                Emri = "Vera Berisha",
                Email = "vera.berisha@example.com",
                Mosha = 21,
                Specialiteti = "Rrjetet e Kompjuterit",
                DataRegjistrimit = DateTime.Now.AddMonths(-4)
            });

            studentet.Add(new Studenti
            {
                Id = ++idCounter,
                Emri = "Arben Muça",
                Email = "arben.muca@example.com",
                Mosha = 22,
                Specialiteti = "Siguria e Informacionit",
                DataRegjistrimit = DateTime.Now.AddMonths(-2)
            });
        }

        /// <summary>
        /// LEXO - Merr listën e të gjithë studentëve
        /// </summary>
        /// <returns>Lista e të gjithë studentëve</returns>
        public static List<Studenti> MerroGjithëStudentët()
        {
            return new List<Studenti>(studentet);
        }

        /// <summary>
        /// LEXO - Merr studentë sipas ID-t
        /// </summary>
        /// <param name="id">ID-ja e studentit</param>
        /// <returns>Studenti ose null nëse nuk gjendet</returns>
        public static Studenti? MerroStudentin(int id)
        {
            return studentet.FirstOrDefault(s => s.Id == id);
        }

        /// <summary>
        /// KRIJO - Shto studentë të ri në depozitë
        /// </summary>
        /// <param name="studentiBri">Studenti i ri për të shtuar</param>
        /// <returns>Studenti i shtuar me ID</returns>
        public static Studenti ShtoStudentin(Studenti studentiBri)
        {
            studentiBri.Id = ++idCounter;
            studentiBri.DataRegjistrimit = DateTime.Now;
            studentet.Add(studentiBri);
            return studentiBri;
        }

        /// <summary>
        /// PËRDITËSO - Përditëso të dhënat e studentit ekzistues
        /// </summary>
        /// <param name="id">ID-ja e studentit</param>
        /// <param name="studentiBri">Të dhënat e reja</param>
        /// <returns>true nëse u përditësua, false nëse studenti nuk u gjet</returns>
        public static bool PërditësoStudentin(int id, Studenti studentiBri)
        {
            var studentiShfletues = studentet.FirstOrDefault(s => s.Id == id);
            
            if (studentiShfletues == null)
                return false;

            // Përditëso vetitë
            studentiShfletues.Emri = studentiBri.Emri;
            studentiShfletues.Email = studentiBri.Email;
            studentiShfletues.Mosha = studentiBri.Mosha;
            studentiShfletues.Specialiteti = studentiBri.Specialiteti;
            
            return true;
        }

        /// <summary>
        /// FSHI - Fshi studentë nga depozita
        /// </summary>
        /// <param name="id">ID-ja e studentit për fshirje</param>
        /// <returns>true nëse u fshi, false nëse studenti nuk u gjet</returns>
        public static bool FshiStudentin(int id)
        {
            var studentiShfletues = studentet.FirstOrDefault(s => s.Id == id);
            
            if (studentiShfletues == null)
                return false;

            studentet.Remove(studentiShfletues);
            return true;
        }

        /// <summary>
        /// Merr numrin total të studentëve
        /// </summary>
        /// <returns>Numri i studentëve</returns>
        public static int MerroNumrinTotalStudentesh()
        {
            return studentet.Count;
        }
    }
}
