// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.

using System.Resources;
using System.Runtime.CompilerServices;

// PowerApps
[assembly: InternalsVisibleTo("Microsoft.PowerFx.DataflowAnalysis")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.DataflowAnalysis.Tests")]
[assembly: InternalsVisibleTo("CanvasEngine")]
[assembly: InternalsVisibleTo("DocumentServer")]
[assembly: InternalsVisibleTo("DocumentServer.Common.Tests")]
[assembly: InternalsVisibleTo("DocumentServer.Core")]
[assembly: InternalsVisibleTo("DocumentServer.Tests")]
[assembly: InternalsVisibleTo("DocumentServer.Core.Tests")]
[assembly: InternalsVisibleTo("DocumentServer.Core.Tests.WithDataflow")]
[assembly: InternalsVisibleTo("DocumentServer.Core.LargeTests")]
[assembly: InternalsVisibleTo("DocumentServer.Core.LargeTests.WithDataflow")]
[assembly: InternalsVisibleTo("DocumentServer.Core.AppLoad.Tests")]
[assembly: InternalsVisibleTo("DocumentServer.Core.ALM.Tests")]
[assembly: InternalsVisibleTo("DocumentServer.Core.PCF.Tests")]
[assembly: InternalsVisibleTo("DocumentServer.Web.Tests")]
[assembly: InternalsVisibleTo("DocumentServer.Controllers")]
[assembly: InternalsVisibleTo("DocumentServer.Http.Host")]
[assembly: InternalsVisibleTo("DocumentServer.Local.Host")]
[assembly: InternalsVisibleTo("Transport.Runtime")]
[assembly: InternalsVisibleTo("Transport.Codegen")]
[assembly: InternalsVisibleTo("Microsoft.AppMagic.BackCompatTests")]
[assembly: InternalsVisibleTo("PowerFx.Repl")]

// JS Egnine
[assembly: InternalsVisibleTo("PowerFx.Js.Tests")]
[assembly: InternalsVisibleTo("PowerFx.JS.Runner")]

// SQL engine 
[assembly: InternalsVisibleTo("PowerFx.Dataverse.Tests")]
[assembly: InternalsVisibleTo("PowerFx.Dataverse")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.Dataverse.Sql")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.Dataverse.Core")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.Dataverse.Parser")]

// PowerFx
[assembly: InternalsVisibleTo("Microsoft.PowerFx.Interpreter")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.Connectors")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.LanguageServerProtocol")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.Json")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.Repl")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.Core.Tests")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.Interpreter.Tests")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.Json.Tests")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.Connectors.Tests")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.TexlFunctionExporter")]

// NL
[assembly: InternalsVisibleTo("Microsoft.PowerFx.NaturalLanguage")]
[assembly: InternalsVisibleTo("Microsoft.PowerFx.NLEngine")]

[assembly: NeutralResourcesLanguage("en-US", UltimateResourceFallbackLocation.Satellite)]
