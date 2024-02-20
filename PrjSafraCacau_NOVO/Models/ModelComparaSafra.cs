using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace PrjSafraCacauNOVO.Models
{
    public class ModelComparaSafra
    {
        public IList<DadosQuadras> dadosQuadras { get; set; }
        public IList<ProducaoEmCurso> producaoEmCursos { get; set; }
        public IList<SetorArea> setorAreas { get; set; }

        public IList<TipoCultura> tipoCulturas { get; set; }

        public IList<Plantio> plantios { get; set; }

        public ModelComparaSafra()
        {
            dadosQuadras = new List<DadosQuadras>();
            producaoEmCursos = new List<ProducaoEmCurso>();
            setorAreas = new List<SetorArea>();
            tipoCulturas = new List<TipoCultura>();
            plantios = new List<Plantio>();
        }

    }

    public class DadosQuadras
    {
        public string Setor { get; set; }
        public string Safra { get; set; }
        public string Lote { get; set; }
        public string Gleba { get; set; }
        public string Qua { get; set; }

        public DateTime DataP { get; set; }
        public Int16 TipoProd { get; set; }
        public double Quant_Fr { get; set; }
        public double Quant_Ri { get; set; }
        public double Quant_Pa { get; set; }
        public double NQuant { get; set; }
        public double Aprove { get; set; }
        public double Desaprove { get; set; }
        public double Bom { get; set; }
        public double Pequeno { get; set; }
        public double Po { get; set; }
        public double Mofo { get; set; }
        public int PeriodoN { get; set; }
        public Int16 Filtro { get; set; }
    }

    public class ProducaoEmCurso
    {
        public string Setor { get; set; }
        public string Qua { get; set; }

        public double TotProdVir { get; set; }
        public double TotProdVir_FINO { get; set; }
        public double TotProdVir_Dalton { get; set; }
        public Int16 Filtro { get; set; }
    }
    public class SetorArea
    {
        public string Setor { get; set; }
        public string Quadra { get; set; }
        public double TotArea { get; set; }
        
        public Int16 Filtro { get; set; }
    }
    public class TipoCultura
    {
        public string Cultura { get; set; }
        public string Variedade { get; set; }
        public string Cult_Desc { get; set; }
        public string Var_Desc { get; set; }
        public int Inicio_Pro { get; set; }

        public string Clonal { get; set; }
    }

    
    public class Plantio
    {
        public string Qua { get; set; }
        public string Cultura { get; set; }
        public string Variedade { get; set; }

        public DateTime data_plant { get; set; }

        public double TotPlantio { get; set; }

        public Int16 Filtro { get; set; }

    }

    public class GraficoModelo
    {
        public string local { get; set; }   

        public SolidColorBrush cor { get; set; }
        public List<double> quant { get; set; }

        public GraficoModelo()
        {
            quant = new List<double>();
        }

    }


}
