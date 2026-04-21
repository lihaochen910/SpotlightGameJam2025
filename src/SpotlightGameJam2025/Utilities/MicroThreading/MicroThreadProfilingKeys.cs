// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Foster.Framework.Diagnostics;


namespace Foster.Framework.MicroThreading;

public static class MicroThreadProfilingKeys
{
    public static readonly ProfilingKey ProfilingKey = new("Running MicroThread");
}
