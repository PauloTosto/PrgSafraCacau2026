using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrjSafraCacauNOVO.Models
{
    public class ApiTimacDados
    {
        public List<ApiResultado> apiResultados { get; set; }
        public List<ApiProdutosCacau> apiProdutosCacaus { get; set; }
        public ApiTimacDados()
        {
    
        }
    }

    public class ApiResultado
    {
        public string Nome { get; set; }
        public double Geral { get; set; }
        public double Q_Select { get; set; }
        public double Saf { get; set; }
        public double Q_NSelect { get; set; }
        public double ARatear { get; set; }
        public string Setor { get; set; }
        public int Ordem { get; set; }
    }

    public class ApiProdutosCacau
    {
        public string Nome { get; set; }
        public double Geral { get; set; }
        public double Q_Select { get; set; }
        public double Saf { get; set; }
        public double Q_NSelect { get; set; }
        public double Area { get; set; }
        public string Setor { get; set; }
        public int Ordem { get; set; }
    }
 
    
    




}
