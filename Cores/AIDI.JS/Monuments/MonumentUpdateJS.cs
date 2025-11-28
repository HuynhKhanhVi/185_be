using AIDI.Define;
using AIDI.JS.Filters;
using AIDI.Model.Databases.MonumentFiles;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Monuments
{
    public class MonumentUpdateJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Global.DataInvalid)]
        public string ID { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Monument.NameEmpty)]
        public string Name { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Monument.RecognitionDecisionEmpty)]
        public string RecognitionDecision { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Monument.AddressEmpty)]
        public string Address { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Monument.YearOfConstructionEmpty)]
        public string YearOfConstruction { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Monument.RatingEmpty)]
        public string Rating { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Monument.LocationEmpty)]
        public string Location { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Monument.TypeOfMonumentEmpty, exists: new object
            [] { (int)MonumentConstants.TypeOfMonuments.SpecialNationalLevel, (int)MonumentConstants.TypeOfMonuments.NationalLevel, (int)MonumentConstants.TypeOfMonuments.CityLevel })]
        public int? TypeOfMonument { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Monument.PriorityModeEmpty, exists: new object[] { (int)MonumentConstants.PriorityModes.AlwayPriority, (int)MonumentConstants.PriorityModes.AppearByDatePosted, (int)MonumentConstants.PriorityModes.Hidden })]
        public int? PriorityMode { get; set; }

        public string Description { get; set; }

        public IList<MonumentSectionCreateJS> SectionInserts { get; set; }

        public IList<MonumentSectionCreateJS> SectionUpdates { get; set; }

        public IEnumerable<IFormFile> FileAvatars { get; set; }

        public IEnumerable<IFormFile> FileAvatar2s { get; set; }

        public IEnumerable<IFormFile> FileVideos { get; set; }

        public IEnumerable<IFormFile> FileImageObjects { get; set; }

        public IEnumerable<IFormFile> FileImageDetails { get; set; }

        public IEnumerable<IFormFile> FileModel3Ds { get; set; }

        public IEnumerable<IFormFile> FileStructures { get; set; }

        public IEnumerable<IFormFile> FileImageTechs { get; set; }

        public IEnumerable<IFormFile> FileMaps { get; set; }

        public IEnumerable<MonumentFileModel> FileDeletes { get; set; }

        public IEnumerable<string> SectionDeletes { get; set; }

        public IEnumerable<string> SectionImageDeletes { get; set; }
    }
}
