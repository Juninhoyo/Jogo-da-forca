using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JogoDaForca.Models
{
    public class DesenhoForca
    {
        private string[] etapas = 
        {
            @"
             _______
            |       |
            |
            |
            |
           _|_
            ",
            @"
             _______
            |       |
            |       O
            |
            |
           _|_
            ",
            @"
             _______
            |       |
            |       O
            |       |
            |
           _|_
            ",
            @"
            _______
            |       |
            |       O
            |      /|
            |
            _|_
            ",
            @"
            _______
            |       |
            |       O
            |      /|\
            |
            _|_
            ",
            @"
            _______
            |       |
            |       O
            |      /|\
            |      /
            _|_
            ",
            @"
            _______
            |       |
            |       O
            |      /|\
            |      / \
            _|_
            "
        };
        public void MostrarEtapa(int erros)
        {
        if (erros < 0 ) erros = 0;
        if (erros >= etapas.Length) erros = etapas.Length - 1;   
        Console.WriteLine(etapas[erros]);
        }
        public int ErrosMaximos()
        {
            return etapas.Length - 1;
        } 
    }
}   