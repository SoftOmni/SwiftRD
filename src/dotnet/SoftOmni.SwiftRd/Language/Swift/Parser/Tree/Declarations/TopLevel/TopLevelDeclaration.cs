using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Application.UI.Icons.CompiledIcons;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.Files;
using JetBrains.ReSharper.Psi.Parsing;
using JetBrains.ReSharper.Psi.Tree;
using JetBrains.Text;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Implementations.InternalNodes;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Base.Interfaces.Root;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements;
using SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.StatementGroups;
using SoftOmni.SwiftRd.Language.Swift.ProjectModels.SwiftPackageManager.Packages.Products;
using SoftOmni.SwiftRd.Language.Swift.Semantics.Context;
using SoftOmni.SwiftRd.Resources.Icons.Language;
using IStatement = SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Statements.IStatement;

namespace SoftOmni.SwiftRd.Language.Swift.Parser.Tree.Declarations.TopLevel;

public class TopLevelDeclaration : SwiftCompositeNode, ITopLevelDeclaration
{
    public bool HasExecutableCode { get; private set; }

    public bool IsAllowedExecutableCode { get; internal set; }

    private List<IStatementGroup> _statementGroups { get; }
    
    private Dictionary<IStatementGroup, int> _statementGroupStartIndexes { get; }
    
    private List<IStatement> _statements { get; }
    
    public List<IDeclaration> Declarations { get; }

    internal readonly List<IExecutableProduct> UnderlyingExecutableProductsWhichAllowExecutableCode;

    internal readonly LocalSwiftSemanticalContext UnderlyingLocalFileSemanticalContext;

    internal TopLevelDeclaration(IEditableBuffer buffer, IEnumerable<ISwiftNode<SwiftCompositeNode>> children,
        List<IStatementGroup> statementGroups, List<IDeclaration> declarations)
        : base(buffer, children)
    {
        _statementGroups = statementGroups;
        _statementGroupStartIndexes = [];
        _statements = [];

        CachingLexer = null!;
        ModificationCounter = 0;

        Icon = SwiftIcons.ConstantIcon;
        UnderlyingExecutableProductsWhichAllowExecutableCode = [];

        UnderlyingLocalFileSemanticalContext = new LocalSwiftSemanticalContext();

        Declarations = declarations;

        int index = 0;
        foreach (IStatementGroup group in statementGroups)
        {
            _statementGroupStartIndexes.Add(group, index);
            foreach (IStatement statement in group)
            {
                _statements.Add(statement);
            }

            index += group.Statements.Count;
        }
    }

    public AnyCompiledIconClass Icon { get; }

    public IReadOnlyList<IStatement> Statements => _statements;

    public IReadOnlyList<IExecutableProduct> ExecutableProductsWhichAllowExecutableCode =>
        UnderlyingExecutableProductsWhichAllowExecutableCode;

    IReadOnlyList<IReadOnlyStatement> IReadOnlyTopLevelDeclaration.Statements => Statements;

    public ILocalSwiftSemanticalContext LocalFileSemanticalContext => UnderlyingLocalFileSemanticalContext;

    IReadOnlyLocalSwiftSemanticalContext IReadOnlyTopLevelDeclaration.LocalFileSemanticalContext =>
        LocalFileSemanticalContext;

    public int Count => _statements.Count;

    public bool IsReadOnly => false;

    public PsiFileModificationInfo? GetReParseResult(TreeTextRange modifiedRange, string text)
    {
        throw new NotImplementedException();
    }

    public IFile? ReParse(TreeTextRange modifiedRange, string text)
    {
        throw new NotImplementedException();
    }

    public bool IsInjected()
    {
        throw new NotImplementedException();
    }

    public CachingLexer CachingLexer { get; }

    public int ModificationCounter { get; }

    public bool CanContainCaseInsensitiveReferences => false;

    public new IStatement this[int index]
    {
        get => Statements[index];
        set
        {
            IStatementGroup? parentGroup = (IStatementGroup?)Statements[index].Parent;
            if (parentGroup is null)
            {
                // TODO: Throw exception
                return;
            }

            int groupStartIndex = _statementGroupStartIndexes[parentGroup];
            parentGroup[index - groupStartIndex] = value;
        }
    }

    IReadOnlyStatement IReadOnlyList<IReadOnlyStatement>.this[int index]
        => Statements[index];

    public IEnumerator<IStatement> GetEnumerator()
    {
        return _statements.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator<IReadOnlyStatement> IEnumerable<IReadOnlyStatement>.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Contains(IStatement item)
    {
        return _statements.Contains(item);
    }

    public int IndexOf(IStatement item)
    {
        return _statements.IndexOf(item);
    }

    public void CopyTo(IStatement[] array, int arrayIndex)
    {
        _statements.CopyTo(array, arrayIndex);
    }

    public void Add(IStatement item)
    {
        _statements.Add(item);
    }

    public void Clear()
    {
        _statements.Clear();
    }

    public bool Remove(IStatement item)
    {
        return _statements.Remove(item);
    }

    public void Insert(int index, IStatement item)
    {
        _statements.Insert(index, item);
    }

    public void RemoveAt(int index)
    {
        _statements.RemoveAt(index);
    }

    public void ChangeStatements(IStatementGroup newStatements)
    {
        throw new NotImplementedException();
    }
}
