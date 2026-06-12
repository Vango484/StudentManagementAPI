// Modeli i Studentit - Përfaqëson të dhënat e një studenti

namespace StudentManagementAPI.Models
{
    /// <summary>
    /// Klasa Studenti përfaqëson të dhënat e një studenti në sistem
    /// </summary>
    public class Studenti
    {
        /// <summary>
        /// Identifikues unik i studentit
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Emri i plotë i studentit
        /// </summary>
        public string Emri { get; set; } = string.Empty;

        /// <summary>
        /// Adresa elektronike e studentit
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Mosha e studentit
        /// </summary>
        public int Mosha { get; set; }

        /// <summary>
        /// Specialiteti i studimit të studentit
        /// </summary>
        public string Specialiteti { get; set; } = string.Empty;

        /// <summary>
        /// Data e regjistrimit të studentit
        /// </summary>
        public DateTime DataRegjistrimit { get; set; } = DateTime.Now;
    }
}
