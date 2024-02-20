using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrjSafraCacauNOVO.ExcelApp
{
    class Diversos
    {
    }
    public class SetorDescricao
    {
        public string Cod { get; set; }
        public string Descricao { get; set; }
        public SetorDescricao(string cod, string descricao)
        {
            this.Cod = cod;
            this.Descricao = descricao;
        }
    }

    public class TipoTotalizadores
    {
        public int Totalizador { get; set; }
        public string Descricao { get; set; }
        public string OutroNome { get; set; }
        public TipoTotalizadores(int totalizador, string descricao, string outroNome)
        {
            this.Totalizador = totalizador;
            this.Descricao = descricao;
            this.OutroNome = outroNome;
        }
    }

    public class KeyConsolidado
    {
        public string Setor { get; set; }
        public string Nome { get; set; }

    }
    public class ConsolidadoRentabil
    {

        public double Geral { get; set; }
        public double Q_Select{ get; set; }
        public double Saf { get; set; } // Ebit
        public double Q_NSelect { get; set; }
        public double ARatear { get; set; }
        public ConsolidadoRentabil()
        {
            this.Geral = 0;
            this.Q_NSelect = 0;
            this.Q_Select = 0;
            this.Saf = 0;
            this.ARatear = 0;
        }
    }



}
