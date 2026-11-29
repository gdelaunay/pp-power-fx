// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.

using System.Runtime.CompilerServices;

#if NET462
using System.Reflection;
using System.Resources;

[assembly: AssemblyVersionAttribute("1.99.0")]
[assembly: NeutralResourcesLanguage("en-US", UltimateResourceFallbackLocation.MainAssembly)]
#endif

[assembly: InternalsVisibleTo("Microsoft.PowerFx.Interpreter.Tests")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.Json.Tests")]
[assembly: InternalsVisibleTo("PowerFx.Js.Tests")]
[assembly: InternalsVisibleTo("PowerFx.Dataverse.Tests")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.Dataverse.Sql")]
