using Microsoft.AspNetCore.Mvc;
using Atividade6_CadastroMB.Models;
using System.Collections.Generic;
using System.Linq;

namespace Atividade6_CadastroMB.Controllers
{
    public class AlunoController : Controller
    {
        // Esta lista estática vai simular o nosso banco de dados na memória
        private static List<Aluno> _alunos = new List<Aluno>();

        // 1. AÇÃO: Listar os Alunos (GET: /Aluno ou /Aluno/Index)
        public IActionResult Index()
        {
            return View(_alunos);
        }

        // 2. AÇÃO: Abrir o formulário de Cadastro (GET: /Aluno/Cadastrar)
        public IActionResult Cadastrar()
        {
            return View();
        }

        // 3. AÇÃO: Receber os dados do formulário (POST: /Aluno/Cadastrar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cadastrar(Aluno aluno)
        {
            // O Model Binding preenche o objeto 'aluno' automaticamente aqui!
            
            // Verifica se o formulário atende todas as regras de validação do Model
            if (ModelState.IsValid)
            {
                _alunos.Add(aluno); // Salva na nossa lista na memória
                return RedirectToAction(nameof(Index)); // Redireciona de volta para a listagem
            }

            // Se os dados forem inválidos (ex: e-mail incorreto), devolve o aluno
            // para a tela exibir os erros de validação
            return View(aluno);
        }
    }
}