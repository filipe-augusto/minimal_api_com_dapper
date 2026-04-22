using System.ComponentModel.DataAnnotations;

public class Usuario
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome do usuário é obrigatório.")]
    [StringLength(255, ErrorMessage = "O campo nome deve ter no maximo 255 caracteres.")]
    public string? NomeUsuario { get; set; }

    [Required(ErrorMessage = "A senha  do usuário é obrigatório.")]
    [StringLength(255, ErrorMessage = "O campo senha deve ter no maximo 255 caracteres.")]
    public string? HashSenha { get; set; }

    [Required(ErrorMessage = "O perfil do usuário é obrigatório.")]
    public int PerfilId { get; set; }
}