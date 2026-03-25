using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WsSoftcar.Model;

namespace WsSoftcar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private static List<Cliente> lista = new List<Cliente>();

        [HttpGet]
        public List<Cliente> GetLista()
        {
            return lista;
        }

        [HttpPost]
        public string PostIncluir(Cliente cliente) {
            lista.Add(cliente);
            return "Sucesso cliente incluído!";
        }

        [HttpPut]
        public string PutAlterar(Cliente cliente)
        {
            var existe = lista.Where(cli => cli.Id == cliente.Id)
                                  .FirstOrDefault();
            //select * from cliente
            //where id = ?
            //limit 1
            if (existe != null) {
                existe.Telefone = cliente.Telefone;
                existe.Nome = cliente.Nome;
                existe.Razao = cliente.Razao;
                existe.Email = cliente.Email;
                existe.Status = cliente.Status;

                return "Sucesso! client alterado.";
            } else {
                return "Erro! cliente não encontrado";
            }
        }

        [HttpDelete("{id}")]
        public string Delete(Guid id) {
            var existe = lista.Where(cli => cli.Id == id)
                                  .FirstOrDefault();
            if (existe != null)
            {
                lista.Remove(existe);
                return "Sucesso! cliente excluído.";
            }
            else
            {
                return "Erro! cliente não encontrado";
            }
        }

        [HttpGet("{id}")]
        public Cliente GetById(string id)
        {
            var cliente = lista.Where(cli => cli.Id.ToString() == id)
                                    .FirstOrDefault();

            return cliente;
        }
    }
}
