// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.

using System.Globalization;
using System.Runtime.CompilerServices;

namespace Pp
{
    /// <summary>
    /// Fige la culture des assemblies de test du fork.
    /// La suite upstream suppose un agent en anglais (windows-latest) ; elle est
    /// rejouée ici sur un poste en fr-FR, où des centaines de tests échouent sur
    /// des messages et des noms d'affichage localisés. Les tests qui changent
    /// explicitement de culture restent maîtres de leur valeur.
    /// </summary>
    internal static class TestCulture
    {
        [ModuleInitializer]
        internal static void Initialize()
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("en-US");
        }
    }
}
