using System;
using JetBrains.DocumentManagers;
using JetBrains.Metadata.Reader.API;
using JetBrains.ProjectModel;
using JetBrains.ReSharper.Psi;
using JetBrains.Util;
using SoftOmni.SwiftRd.Language.Swift.ProjectModels.Modules;

namespace SoftOmni.SwiftRd.Language.Swift.ProjectModels;

public class SwiftPsiSourceFile : PsiSourceFileFromPath
{
    public SwiftPsiSourceFile(IProjectFileExtensions projectFileExtensions, PsiProjectFileTypeCoordinator projectFileTypeCoordinator,
        SwiftPsiModule module, VirtualFileSystemPath path, Func<PsiSourceFileFromPath, bool> validityCheck,
        Func<PsiSourceFileFromPath, IPsiSourceFileProperties> propertiesFactory, DocumentManager documentManager,
        IModuleReferenceResolveContext resolveContext, CachedFileSystemData? cachedFileSystemData = null)
        : base(projectFileExtensions, projectFileTypeCoordinator, module, path, validityCheck, propertiesFactory, documentManager, resolveContext,
            cachedFileSystemData)
    {
        
    }
}
