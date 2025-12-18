using System.Runtime.ConstrainedExecution;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;

namespace E_commerce_platform.Models
{
    //Cette page a besoin d’un modèle pour afficher :

//l’ID de la requête

//indiquer si cet ID doit être affiché ou non
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
