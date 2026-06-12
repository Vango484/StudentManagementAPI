// Kontrolluesi i Studentëve - Përfshirë të gjitha endpoint-et CRUD

using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Models;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Controllers
{
    /// <summary>
    /// Kontrolluesi për menaxhimin e studentëve
    /// Siguron endpoint-et për operacione CRUD
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class StudentetController : ControllerBase
    {
        /// <summary>
        /// GET: api/studentet
        /// Merr listën e të gjithë studentëve
        /// </summary>
        /// <returns>Lista e studentëve</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<Studenti>> MerroGjithëStudentët()
        {
            try
            {
                var studentet = DepozitaStudentesh.MerroGjithëStudentët();
                return Ok(new
                {
                    statusi = "sukses",
                    mesazhi = $"U gjetën {studentet.Count} studentë",
                    te_dhenat = studentet
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    statusi = "gabim",
                    mesazhi = ex.Message
                });
            }
        }

        /// <summary>
        /// GET: api/studentet/{id}
        /// Merr studentë sipas ID-t
        /// </summary>
        /// <param name="id">ID-ja e studentit</param>
        /// <returns>Studenti i kërkuar</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Studenti> MerroStudentin(int id)
        {
            try
            {
                var studenti = DepozitaStudentesh.MerroStudentin(id);
                
                if (studenti == null)
                {
                    return NotFound(new
                    {
                        statusi = "gabim",
                        mesazhi = $"Studenti me ID {id} nuk u gjet"
                    });
                }

                return Ok(new
                {
                    statusi = "sukses",
                    mesazhi = "Studenti u gjet me sukses",
                    te_dhenat = studenti
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    statusi = "gabim",
                    mesazhi = ex.Message
                });
            }
        }

        /// <summary>
        /// POST: api/studentet
        /// Krijo studentë të ri
        /// </summary>
        /// <param name="studentiBri">Të dhënat e studentit të ri</param>
        /// <returns>Studenti i shtuar</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Studenti> ShtoStudentin([FromBody] Studenti studentiBri)
        {
            try
            {
                // Validimi i të dhënave hyrëse
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        statusi = "gabim",
                        mesazhi = "Të dhënat e hyrjes nuk janë të vlefshme",
                        gabime = ModelState.Values.SelectMany(v => v.Errors)
                    });
                }

                // Validimi shtesë
                if (string.IsNullOrWhiteSpace(studentiBri.Emri))
                {
                    return BadRequest(new
                    {
                        statusi = "gabim",
                        mesazhi = "Emri i studentit është i detyrueshëm"
                    });
                }

                if (string.IsNullOrWhiteSpace(studentiBri.Email))
                {
                    return BadRequest(new
                    {
                        statusi = "gabim",
                        mesazhi = "Email i studentit është i detyrueshëm"
                    });
                }

                if (studentiBri.Mosha < 16 || studentiBri.Mosha > 100)
                {
                    return BadRequest(new
                    {
                        statusi = "gabim",
                        mesazhi = "Mosha duhet të jetë midis 16 dhe 100 vitesh"
                    });
                }

                var studentiShtu = DepozitaStudentesh.ShtoStudentin(studentiBri);
                
                return CreatedAtAction(nameof(MerroStudentin), new { id = studentiShtu.Id }, new
                {
                    statusi = "sukses",
                    mesazhi = "Studenti u shtua me sukses",
                    te_dhenat = studentiShtu
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    statusi = "gabim",
                    mesazhi = ex.Message
                });
            }
        }

        /// <summary>
        /// PUT: api/studentet/{id}
        /// Përditëso të dhënat e studentit ekzistues
        /// </summary>
        /// <param name="id">ID-ja e studentit</param>
        /// <param name="studentiBri">Të dhënat e reja</param>
        /// <returns>Mesazh suksesi ose gabimi</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult PërditësoStudentin(int id, [FromBody] Studenti studentiBri)
        {
            try
            {
                // Validimi i të dhënave hyrëse
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        statusi = "gabim",
                        mesazhi = "Të dhënat e hyrjes nuk janë të vlefshme"
                    });
                }

                // Validimi shtesë
                if (string.IsNullOrWhiteSpace(studentiBri.Emri))
                {
                    return BadRequest(new
                    {
                        statusi = "gabim",
                        mesazhi = "Emri i studentit është i detyrueshëm"
                    });
                }

                if (studentiBri.Mosha < 16 || studentiBri.Mosha > 100)
                {
                    return BadRequest(new
                    {
                        statusi = "gabim",
                        mesazhi = "Mosha duhet të jetë midis 16 dhe 100 vitesh"
                    });
                }

                var u_përditësua = DepozitaStudentesh.PërditësoStudentin(id, studentiBri);

                if (!u_përditësua)
                {
                    return NotFound(new
                    {
                        statusi = "gabim",
                        mesazhi = $"Studenti me ID {id} nuk u gjet"
                    });
                }

                return Ok(new
                {
                    statusi = "sukses",
                    mesazhi = "Studenti u përditësua me sukses",
                    te_dhenat = DepozitaStudentesh.MerroStudentin(id)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    statusi = "gabim",
                    mesazhi = ex.Message
                });
            }
        }

        /// <summary>
        /// DELETE: api/studentet/{id}
        /// Fshi studentë nga sistemi
        /// </summary>
        /// <param name="id">ID-ja e studentit për fshirje</param>
        /// <returns>Mesazh suksesi ose gabimi</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult FshiStudentin(int id)
        {
            try
            {
                var u_fshi = DepozitaStudentesh.FshiStudentin(id);

                if (!u_fshi)
                {
                    return NotFound(new
                    {
                        statusi = "gabim",
                        mesazhi = $"Studenti me ID {id} nuk u gjet"
                    });
                }

                return Ok(new
                {
                    statusi = "sukses",
                    mesazhi = $"Studenti me ID {id} u fshi me sukses"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    statusi = "gabim",
                    mesazhi = ex.Message
                });
            }
        }

        /// <summary>
        /// GET: api/studentet/info/totali
        /// Merr numrin total të studentëve
        /// </summary>
        /// <returns>Numri i studentëve</returns>
        [HttpGet("info/totali")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult MerroTotalin()
        {
            try
            {
                var totali = DepozitaStudentesh.MerroNumrinTotalStudentesh();
                return Ok(new
                {
                    statusi = "sukses",
                    mesazhi = "Totali i studentëve u gjet me sukses",
                    te_dhenat = new { totali = totali }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    statusi = "gabim",
                    mesazhi = ex.Message
                });
            }
        }
    }
}
