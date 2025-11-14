using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Tafner.API.Models;

namespace Tafner.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventoController : ControllerBase
    {
        public IEnumerable< Evento> _evento = new Evento[]
        {
            new Evento()
            {
                EventoId = 1,
                Local = "São Paulo",
                DataEvento = DateTime.Now.AddDays(2),
                Tema = "Angular e .NET Core",
                QtdPessoas = 250,
                Lote = "1º Lote",
                ImagemURL = "foto.png"  
            },
            new Evento()
            {
                EventoId = 2,
                Local = "São Paulo",
                DataEvento = DateTime.Now.AddDays(3),
                Tema = "Angular e .NET Core e suas novidades",
                QtdPessoas = 250,
                Lote = "2º Lote",
                ImagemURL = "foto1.png"  
            }

        };
        
        public EventoController()
        {
            
        }

        [HttpGet]
        public IEnumerable< Evento> Get()
        {
            return _evento;
        }

        [HttpGet("{id}")]
        public IEnumerable<Evento> GetById(int id)
        {
            return _evento.Where(evento => evento.EventoId == id);
        }

        [HttpPost]
        public string Post()
        {
            return "Teste de API funcionando com Post!";
        }

        [HttpPut("{id}")]
        public string Put(int id)
        {
            return $"Teste de API funcionando com Put id = {id}!";
        }

        [HttpDelete("{id}")]
        public string Delete(int id)    
        {
            return $"Teste de API funcionando com Delete id = {id}!";
        }
    }   
}
