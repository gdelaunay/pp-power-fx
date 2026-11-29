// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.

using System.Runtime.CompilerServices;

// Consommateurs du fork : accès aux internes de Core, Interpreter et Json.
[assembly: InternalsVisibleTo("Pp.Canvas")]
[assembly: InternalsVisibleTo("Pp.Canvas.Tests")]
[assembly: InternalsVisibleTo("PpFx")]
[assembly: InternalsVisibleTo("pp-canvas")]
[assembly: InternalsVisibleTo("PpCanvas.Tests")]

// Renommage d'assembly du fork : Core doit continuer d'ouvrir ses internes à
// Interpreter et Json, dont le nom d'assembly n'est plus celui d'upstream.
[assembly: InternalsVisibleTo("Pp.PowerFx.Interpreter")]
[assembly: InternalsVisibleTo("Pp.PowerFx.Json")]
