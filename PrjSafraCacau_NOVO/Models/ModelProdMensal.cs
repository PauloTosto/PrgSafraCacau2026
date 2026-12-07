using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrjSafraCacauNOVO.Models
{

    public class ModelProdMensal
    {
        public string Setor { get; set; } //2
        public string Gleba { get; set; } //4
        public string Quadra { get; set; } //3

        public string Ano { get; set; }

        public int Periodo { get; set; }
       // necessario para o emcurso
        public string MesEmCurso { get; set; }
        public Int16 Tipo { get; set; }

        public string Descricao { get; set; } //3
        public double Area { get; set; }

        public double Plantas { get; set; }

        public double Novas { get; set; }

        public double ProdVir { get; set; }

        public double ProdVir_Fino { get; set; }

        public double ProdVir_Dalton { get; set; }

        public double ProdVir_Tipo1 { get; set; }

        public double Adultas { get; set; }

        public IList<QuantPeriodo> quantMeses { get; set; }

        public double QuantNovo { get; set; }
        public IList<ProdutividadePeriodo> produtividadeMeses { get; set; }

        public Int16 Filtro { get; set; }

        public double ProdutivNovo { get; set; }

        public double ProdPlantNovo { get; set; }

        public ModelProdMensal()
        {
            quantMeses = new List<QuantPeriodo>();

            produtividadeMeses = new List<ProdutividadePeriodo>();
        }
        public ModelProdMensal(int nperiodo)
        {
            quantMeses = new List<QuantPeriodo>();
            for (int i = 0; i < nperiodo; i++)
            {
                QuantPeriodo obj = new QuantPeriodo(i);
                quantMeses.Add(obj);

            }
            produtividadeMeses = new List<ProdutividadePeriodo>();
            for (int i = 0; i < nperiodo; i++)
            {
                ProdutividadePeriodo obj = new ProdutividadePeriodo(i);
                produtividadeMeses.Add(obj);

            }



        }

    }
    public class QuantPeriodo
    {
        // public IList<double> quantPeriodos { get; set; }
        public double Quant { get; set; }
        public int Periodo { get; set; }
        public QuantPeriodo(int nperiodo)
        {
            /* quantPeriodos = new List<double>();
             for (int i = 0; i < nperiodo; i++)
             {
                 quantPeriodos.Add(0);
             }*/
            Periodo = nperiodo;
        }
    }

    public class ProdutividadePeriodo
    {
        public double Produtiv { get; set; }
        public double ProdPlant { get; set; }
        public int PosSetor { get; set; }
        public int PosGeral { get; set; }
        public int Periodo { get; set; }
        public ProdutividadePeriodo(int nperiodo)
        {
            Periodo = nperiodo;
            Produtiv = 0;
            ProdPlant = 0;
            PosSetor = 0;
            PosGeral = 0;
            Periodo = nperiodo;

        }


    }

}
