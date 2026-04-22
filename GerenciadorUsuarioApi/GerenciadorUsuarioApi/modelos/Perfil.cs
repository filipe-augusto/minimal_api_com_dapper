
using System.ComponentModel.DataAnnotations;
public class Perfil
{
    public int PerfilId { get; set; }

        [Required(ErrorMessage = "O nome do perfil é obrigatório.")]
    [StringLength(255, ErrorMessage = "O campo perfil deve ter no maximo 255 caracteres.")]
    public string? NomePerfil { get; set; }
}