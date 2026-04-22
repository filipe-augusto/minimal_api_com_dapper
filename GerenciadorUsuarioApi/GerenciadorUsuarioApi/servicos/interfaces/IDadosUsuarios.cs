namespace GerenciadorUsuarioApi.servicos.interfaces
{
    public interface IDadosUsuarios
    {
        Task<IEnumerable<Usuario>> ObterUsuarios();
        Task<Usuario> ObterUsuarioPorId(int id);
        Task<Usuario> CriarUsuario(Usuario usuario);
        Task<bool> AtualizarUsuario(Usuario usuario);
        Task<bool> ExcluirUsuario(int id);
    }
}