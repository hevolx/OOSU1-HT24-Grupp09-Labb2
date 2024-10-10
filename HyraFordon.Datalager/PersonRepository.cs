using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyraFordon.Datalager
{
    public class PersonRepository
    {
        private Databas databas;
        private PersonRepository() 
        {
            databas = Databas.Instans;
        }
        public List<Person> HämtaPersoner();
        return databas.HämtaPersoner
    }
}
