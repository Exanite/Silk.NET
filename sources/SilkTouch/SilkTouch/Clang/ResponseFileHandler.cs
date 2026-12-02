using System.CommandLine;
using System.CommandLine.Parsing;
using System.Diagnostics.CodeAnalysis;
using System.IO.Hashing;
using System.Runtime.InteropServices;
using System.Text;
using ClangSharp;
using Microsoft.Extensions.FileSystemGlobbing;
using Microsoft.Extensions.Logging;
using Silk.NET.SilkTouch.Clang.ClangSharp;
using static ClangSharp.Interop.CXTranslationUnit_Flags;

namespace Silk.NET.SilkTouch.Clang;

/// <summary>
/// Reads a response file (rsp) containing ClangSharpPInvokeGenerator command line arguments.
/// </summary>
[SuppressMessage("ReSharper", "InconsistentNaming")]
public partial class ResponseFileHandler(ILogger<ResponseFileHandler> logger)
{
    /// <summary>
    /// Reads the given string array as ClangSharpPInvokeGenerator arguments from a response file.
    /// </summary>
    /// <param name="args">The arguments read from the rsp file.</param>
    /// <param name="directory">The directory in which the rsp file resides.</param>
    /// <param name="filePath">The file path from which the response file arguments were read.</param>
    /// <returns></returns>
    public ResponseFile ReadResponseFile(
        IReadOnlyList<string> args,
        string? directory = null,
        string? filePath = null
    )
    {
        logger.LogTrace("ClangSharp command line arguments: {0}", string.Join(" ", args));

        // Begin verbatim ClangSharp code: https://github.com/dotnet/ClangSharp/blob/60b07bb5fff522a7486cffeab6396b9c94779718/sources/ClangSharpPInvokeGenerator/Program.cs
        var errorList = new List<string>(s_parser.Errors);
        var warningList = new List<string>(s_parser.Warnings);

        var additionalArgs = s_additionalOption.GetValues();
        var configSwitches = s_configOption.GetValues();
        var generateSwitches = s_generateOption.GetValues();
        var logSwitches = s_logOption.GetValues();
        var defineMacros = s_defineMacros.GetValues();
        var excludedNames = s_excludedNames.GetValues();
        var files = s_files.GetValues();
        var fileDirectory = s_fileDirectory.SingleValue;
        var headerFile = s_headerFile.SingleValue;
        var includedNames = s_includedNames.GetValues();
        var includeDirectories = s_includeDirectories.GetValues();
        var language = s_language.SingleValue;
        var libraryPath = s_libraryPath.SingleValue;
        var methodClassName = s_methodClassName.SingleValue;
        var methodPrefixToStrip = s_methodPrefixToStrip.SingleValue;
        var typePrefixToStrip = s_typePrefixToStrip.SingleValue;
        var nativeTypeNamesToStrip = s_nativeTypeNamesToStrip.GetValues();
        var namespaceName = s_namespaceName.SingleValue;
        var outputLocation = s_outputLocation.SingleValue;
        var remappedNameValuePairs = s_remappedNameValuePairs.GetValues();
        var remappedTypeNameValuePairs = s_remappedTypeNameValuePairs.GetValues();
        var remappedFieldNameValuePairs = s_remappedFieldNameValuePairs.GetValues();
        var std = s_std.SingleValue;
        var testOutputLocation = s_testOutputLocation.SingleValue;
        var traversalNames = s_traversalNames.GetValues();
        var withConditional = s_withConditional.SingleValue;
        var withAccessSpecifierNameValuePairs = s_withAccessSpecifierNameValuePairs.GetValues();
        var withAttributeNameValuePairs = s_withAttributeNameValuePairs.GetValues();
        var withBaseNameValuePairs = s_withBaseNameValuePairs.GetValues();
        var withCallConvNameValuePairs = s_withCallConvNameValuePairs.GetValues();
        var withClassNameValuePairs = s_withClassNameValuePairs.GetValues();
        var withConstantFoldedValues = s_withConstantFoldedValues.GetValues();
        var withEnumMemberStripNameValuePairs = s_withEnumMemberStripNameValuePairs.GetValues();
        var withEqualityMembers = s_withEqualityMembers.GetValues();
        var withGuidNameValuePairs = s_withGuidNameValuePairs.GetValues();
        var withLengthNameValuePairs = s_withLengthNameValuePairs.GetValues();
        var withLibraryPathNameValuePairs = s_withLibraryPathNameValuePairs.GetValues();
        var withManualImports = s_withManualImports.GetValues();
        var withNamespaceNameValuePairs = s_withNamespaceNameValuePairs.GetValues();
        var withReadonlys = s_withReadonlys.GetValues();
        var withSetLastErrors = s_withSetLastErrors.GetValues();
        var withSuppressGCTransitions = s_withSuppressGCTransitions.GetValues();
        var withTransparentStructNameValuePairs = s_withTransparentStructNameValuePairs.GetValues();
        var withTypeNameValuePairs = s_withTypeNameValuePairs.GetValues();
        var withUsingNameValuePairs = s_withUsingNameValuePairs.GetValues();
        var withPackingNameValuePairs = s_withPackingNameValuePairs.GetValues();
        var withoutAccessSpecifiers = s_withoutAccessSpecifiers.GetValues();
        var withoutAttributes = s_withoutAttributes.GetValues();
        var withoutCallConvs = s_withoutCallConvs.GetValues();
        var withoutConstantFoldedValues = s_withoutConstantFoldedValues.GetValues();
        var withoutEnumMemberStrip = s_withoutEnumMemberStrip.GetValues();
        var withoutEqualityMembers = s_withoutEqualityMembers.GetValues();
        var withoutLibraryPaths = s_withoutLibraryPaths.GetValues();
        var withoutReadonlys = s_withoutReadonlys.GetValues();
        var withoutSetLastErrors = s_withoutSetLastErrors.GetValues();
        var withoutSuppressGCTransitions = s_withoutSuppressGCTransitions.GetValues();
        var withoutTypes = s_withoutTypes.GetValues();
        var withoutUsings = s_withoutUsings.GetValues();

        if (
            !Enum.TryParse<PInvokeGeneratorOutputMode>(
                s_outputMode.SingleValue,
                ignoreCase: true,
                out var outputMode
            )
        )
        {
            errorList.Add(
                $"Error: Unrecognized output mode: {s_outputMode.SingleValue}. Must be one of CSharp or Xml"
            );
        }

        if (files.Length == 0)
        {
            errorList.Add("Error: No input C/C++ files provided. Use --file or -f");
        }

        if (string.IsNullOrWhiteSpace(namespaceName))
        {
            errorList.Add("Error: No namespace provided. Use --namespace or -n");
        }

        if (string.IsNullOrWhiteSpace(outputLocation))
        {
            errorList.Add("Error: No output file location provided. Use --output or -o");
        }

        ParseKeyValuePairs(
            remappedNameValuePairs,
            errorList,
            out Dictionary<string, string> remappedNames
        );
        ParseKeyValuePairs(
            remappedTypeNameValuePairs,
            errorList,
            out Dictionary<string, string> remappedTypeNames
        );
        ParseKeyValuePairs(
            remappedFieldNameValuePairs,
            errorList,
            out Dictionary<string, string> remappedFieldNames
        );
        ParseKeyValuePairs(
            withAccessSpecifierNameValuePairs,
            errorList,
            out Dictionary<string, AccessSpecifier> withAccessSpecifiers
        );
        ParseKeyValuePairs(
            withAttributeNameValuePairs,
            errorList,
            out Dictionary<string, IReadOnlyList<string>> withAttributes
        );
        ParseKeyValuePairs(
            withBaseNameValuePairs,
            errorList,
            out Dictionary<string, IReadOnlyList<string>> withBases
        );
        ParseKeyValuePairs(
            withCallConvNameValuePairs,
            errorList,
            out Dictionary<string, string> withCallConvs
        );
        ParseKeyValuePairs(
            withClassNameValuePairs,
            errorList,
            out Dictionary<string, string> withClasses
        );
        ParseKeyValuePairs(
            withEnumMemberStripNameValuePairs,
            errorList,
            out Dictionary<string, string> withEnumMemberStrip
        );
        ParseKeyValuePairs(
            withGuidNameValuePairs,
            errorList,
            out Dictionary<string, Guid> withGuids
        );
        ParseKeyValuePairs(
            withLengthNameValuePairs,
            errorList,
            out Dictionary<string, string> withLengths
        );
        ParseKeyValuePairs(
            withLibraryPathNameValuePairs,
            errorList,
            out Dictionary<string, string> withLibraryPaths
        );
        ParseKeyValuePairs(
            withNamespaceNameValuePairs,
            errorList,
            out Dictionary<string, string> withNamespaces
        );
        ParseKeyValuePairs(
            withTransparentStructNameValuePairs,
            errorList,
            out Dictionary<
                string,
                (string, PInvokeGeneratorTransparentStructKind)
            > withTransparentStructs
        );
        ParseKeyValuePairs(
            withTypeNameValuePairs,
            errorList,
            out Dictionary<string, string> withTypes
        );
        ParseKeyValuePairs(
            withUsingNameValuePairs,
            errorList,
            out Dictionary<string, IReadOnlyList<string>> withUsings
        );
        ParseKeyValuePairs(
            withPackingNameValuePairs,
            errorList,
            out Dictionary<string, string> withPackings
        );

        foreach (var key in withTransparentStructs.Keys)
        {
            remappedNames.Add(key, key);
        }

        var configOptions = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? PInvokeGeneratorConfigurationOptions.None
            : PInvokeGeneratorConfigurationOptions.GenerateUnixTypes;
        var printConfigHelp = false;

        // `--generate` and `--log` are the canonical homes for the feature and diagnostic switches;
        // the name is the `-c generate-*`/`log-*` token with its prefix stripped.
        foreach (var generateSwitchRaw in generateSwitches)
        {
            var (name, value, hasValue) = SplitConfigSwitch(generateSwitchRaw);
            configOptions = ApplyFullConfigSwitch(
                $"generate-{name}",
                value,
                configOptions,
                testOutputLocation,
                errorList,
                warningList
            );
        }

        foreach (var logSwitchRaw in logSwitches)
        {
            var (name, value, hasValue) = SplitConfigSwitch(logSwitchRaw);
            configOptions = ApplyFullConfigSwitch(
                $"log-{name}",
                value,
                configOptions,
                testOutputLocation,
                errorList,
                warningList
            );
        }

        // `-c` now only carries the four mode families (codegen/file/types/vtbls) plus `help`. The
        // old feature/diagnostic and legacy spellings are still accepted, but route to the dedicated
        // `--generate`/`--log` options with a deprecation warning.
        foreach (var configSwitchRaw in configSwitches)
        {
            var (configSwitch, configSwitchValue, hasValue) = SplitConfigSwitch(configSwitchRaw);

            switch (configSwitch)
            {
                case "?":
                case "h":
                case "help":
                {
                    printConfigHelp = true;
                    break;
                }

                case "codegen":
                case "file":
                case "types":
                case "vtbls":
                {
                    configOptions = ApplyFullConfigSwitch(
                        configSwitch,
                        configSwitchValue,
                        configOptions,
                        testOutputLocation,
                        errorList,
                        warningList
                    );
                    break;
                }

                default:
                {
                    // Resolve any legacy spelling so we can classify the canonical target and point
                    // the user at the new option in a single warning.
                    var canonicalSwitch = configSwitch;
                    var canonicalValue = configSwitchValue;

                    if (s_deprecatedConfigSwitches.TryGetValue(configSwitch, out var canonical))
                    {
                        var canonicalSeparator = canonical.IndexOf('=', StringComparison.Ordinal);
                        canonicalSwitch =
                            canonicalSeparator >= 0 ? canonical[..canonicalSeparator] : canonical;
                        canonicalValue =
                            canonicalSeparator >= 0 ? canonical[(canonicalSeparator + 1)..] : "";
                        hasValue = canonicalSeparator >= 0;
                    }

                    if (canonicalSwitch.StartsWith("generate-", StringComparison.Ordinal))
                    {
                        var name = canonicalSwitch["generate-".Length..];
                        var suggestion = hasValue
                            ? $"--generate {name}={canonicalValue}"
                            : $"--generate {name}";
                        warningList.Add(
                            $"Warning: Config option '-c {configSwitch}' is deprecated and will be removed in a future release. Use '{suggestion}' instead."
                        );
                        configOptions = ApplyFullConfigSwitch(
                            canonicalSwitch,
                            canonicalValue,
                            configOptions,
                            testOutputLocation,
                            errorList,
                            warningList
                        );
                    }
                    else if (canonicalSwitch.StartsWith("log-", StringComparison.Ordinal))
                    {
                        var name = canonicalSwitch["log-".Length..];
                        var suggestion = hasValue
                            ? $"--log {name}={canonicalValue}"
                            : $"--log {name}";
                        warningList.Add(
                            $"Warning: Config option '-c {configSwitch}' is deprecated and will be removed in a future release. Use '{suggestion}' instead."
                        );
                        configOptions = ApplyFullConfigSwitch(
                            canonicalSwitch,
                            canonicalValue,
                            configOptions,
                            testOutputLocation,
                            errorList,
                            warningList
                        );
                    }
                    else
                    {
                        // A canonical/legacy mode family (or an unrecognized switch); ApplyConfigSwitch
                        // reports the legacy-spelling warning or the unrecognized-switch error.
                        configOptions = ApplyFullConfigSwitch(
                            configSwitch,
                            configSwitchValue,
                            configOptions,
                            testOutputLocation,
                            errorList,
                            warningList
                        );
                    }
                    break;
                }
            }
        }

        if (
            !string.IsNullOrWhiteSpace(testOutputLocation)
            && (configOptions & PInvokeGeneratorConfigurationOptions.GenerateTestsNUnit) == 0
            && (configOptions & PInvokeGeneratorConfigurationOptions.GenerateTestsXUnit) == 0
        )
        {
            errorList.Add(
                "Error: No test format provided. Use --config generate-tests-nunit or --config generate-tests-xunit"
            );
        }

        if (printConfigHelp)
        {
            // Modified to better suit Silk.NET
            errorList.Add(
                "Response file contained config ?/h/help option, please consult ClangSharp documentation."
            );
        }
        // End verbatim ClangSharp code

        if (errorList.Count != 0)
        {
            foreach (var error in errorList)
            {
                logger.LogError($"Error in args for '{files.FirstOrDefault()}': {error}");
            }
        }

        headerFile = Path.GetFullPath(headerFile, directory ?? Environment.CurrentDirectory);
        testOutputLocation = Path.GetFullPath(
            testOutputLocation,
            directory ?? Environment.CurrentDirectory
        );
        outputLocation = Path.GetFullPath(
            outputLocation,
            directory ?? Environment.CurrentDirectory
        );
        for (var i = 0; i < traversalNames.Length; i++)
        {
            traversalNames[i] = Path.GetFullPath(
                traversalNames[i],
                directory ?? Environment.CurrentDirectory
            );
        }

        for (var i = 0; i < includeDirectories.Length; i++)
        {
            includeDirectories[i] = Path.GetFullPath(
                includeDirectories[i],
                directory ?? Environment.CurrentDirectory
            );
        }

        var clangCommandLineArgs = string.IsNullOrWhiteSpace(std)
            ? new string[]
            {
                $"--language={language}", // Treat subsequent input files as having type <language>
                "-Wno-pragma-once-outside-header" // We are processing files which may be header files
                ,
            }
            : new string[]
            {
                $"--language={language}", // Treat subsequent input files as having type <language>
                $"--std={std}", // Language standard to compile for
                "-Wno-pragma-once-outside-header" // We are processing files which may be header files
                ,
            };

        clangCommandLineArgs = clangCommandLineArgs
            .Concat(includeDirectories.Select(x => "--include-directory=" + x))
            .ToArray();
        clangCommandLineArgs = clangCommandLineArgs
            .Concat(defineMacros.Select(x => "--define-macro=" + x))
            .ToArray();
        clangCommandLineArgs = clangCommandLineArgs.Concat(additionalArgs).ToArray();

        var translationFlags = CXTranslationUnit_None;

        translationFlags |= CXTranslationUnit_IncludeAttributedTypes; // Include attributed types in CXType
        translationFlags |= CXTranslationUnit_VisitImplicitAttributes; // Implicit attributes should be visited

        // Begin verbatim ClangSharp code: https://github.com/dotnet/ClangSharp/blob/60b07bb5fff522a7486cffeab6396b9c94779718/sources/ClangSharpPInvokeGenerator/Program.cs
        var config = new PInvokeGeneratorConfiguration(
            language,
            std,
            namespaceName,
            outputLocation,
            headerFile,
            outputMode,
            configOptions
        )
        {
            DefaultClass = methodClassName,
            ExcludedNames = excludedNames,
            IncludedNames = includedNames,
            LibraryPath = libraryPath,
            MethodPrefixToStrip = methodPrefixToStrip,
            TypePrefixToStrip = typePrefixToStrip,
            NativeTypeNamesToStrip = nativeTypeNamesToStrip,
            RemappedNames = remappedNames,
            RemappedTypeNames = remappedTypeNames,
            RemappedFieldNames = remappedFieldNames,
            TraversalNames = traversalNames,
            TestOutputLocation = testOutputLocation,
            WithAccessSpecifiers = withAccessSpecifiers,
            WithAttributes = withAttributes,
            WithBases = withBases,
            WithCallConvs = withCallConvs,
            WithClasses = withClasses,
            WithConditional = withConditional,
            WithConstantFoldedValues = withConstantFoldedValues,
            WithEnumMemberStrip = withEnumMemberStrip,
            WithEqualityMembers = withEqualityMembers,
            WithGuids = withGuids,
            WithLengths = withLengths,
            WithLibraryPaths = withLibraryPaths,
            WithManualImports = withManualImports,
            WithNamespaces = withNamespaces,
            WithReadonlys = withReadonlys,
            WithSetLastErrors = withSetLastErrors,
            WithSuppressGCTransitions = withSuppressGCTransitions,
            WithTransparentStructs = withTransparentStructs,
            WithTypes = withTypes,
            WithUsings = withUsings,
            WithPackings = withPackings,
            WithoutAccessSpecifiers = withoutAccessSpecifiers,
            WithoutAttributes = withoutAttributes,
            WithoutCallConvs = withoutCallConvs,
            WithoutConstantFoldedValues = withoutConstantFoldedValues,
            WithoutEnumMemberStrip = withoutEnumMemberStrip,
            WithoutEqualityMembers = withoutEqualityMembers,
            WithoutLibraryPaths = withoutLibraryPaths,
            WithoutReadonlys = withoutReadonlys,
            WithoutSetLastErrors = withoutSetLastErrors,
            WithoutSuppressGCTransitions = withoutSuppressGCTransitions,
            WithoutTypes = withoutTypes,
            WithoutUsings = withoutUsings,
        };
        // End verbatim ClangSharp code

        if (config.GenerateMacroBindings)
        {
            translationFlags |= CXTranslationUnit_DetailedPreprocessingRecord;
        }

        return new ResponseFile(
            errorList,
            config,
            files,
            fileDirectory,
            clangCommandLineArgs,
            translationFlags,
            XxHash64.HashToUInt64(
                Encoding.UTF8.GetBytes(
                    string.Join(
                        '\n',
                        args.Select(x => x.Trim().ToLower().Replace('\\', '/'))
                            .Where(x => x.Length > 0)
                    )
                )
            ),
            filePath
        );
    }

    /// <summary>
    /// Reads the response files matching the given pattern(s) in the given directory.
    /// </summary>
    /// <param name="directory">The directory in which the patterns are applied.</param>
    /// <param name="globs">The glob patterns used to match rsp files.</param>
    /// <returns>The read response files.</returns>
    /// <exception cref="InvalidOperationException">
    /// If the directory name of the file could not be determined.
    /// </exception>
    public IEnumerable<ResponseFile> ReadResponseFiles(
        string directory,
        IReadOnlyList<string> globs
    )
    {
        logger.LogDebug(
            "Looking for response files in {0} (we are in {1})",
            directory,
            Environment.CurrentDirectory
        );
        foreach (var rsp in Glob(globs))
        {
            logger.LogDebug("Reading found file: {0}", rsp);
            var dir =
                Path.GetDirectoryName(rsp)
                ?? throw new InvalidOperationException("Couldn't get directory name of path");
            var read = ReadResponseFile(RspRelativeTo(dir, rsp).ToArray(), dir, rsp);
            yield return read with
            {
                FileDirectory = dir,
            };
        }
    }

    private IEnumerable<string> RspRelativeTo(string directory, string fullPath)
    {
        logger.LogTrace("Reading {0}", fullPath);
        foreach (var arg in File.ReadAllLines(fullPath))
        {
            if (string.IsNullOrWhiteSpace(arg))
            {
                continue;
            }

            if (arg[0] == '@')
            {
                var innerRsp = Path.GetFullPath(arg[1..], directory);
                logger.LogTrace("{0} includes {1}", fullPath, innerRsp);
                foreach (var inner in RspRelativeTo(directory, innerRsp))
                {
                    yield return inner;
                }
            }
            else
            {
                yield return arg;
            }
        }
    }

    internal static IEnumerable<string> Glob(IReadOnlyCollection<string> paths, string? cd = null)
    {
        cd ??= Environment.CurrentDirectory;
        var matcher = new Matcher();
        static string PathFixup(string path)
        {
            if (Path.IsPathFullyQualified(path))
            {
                path = Path.GetRelativePath(Path.GetPathRoot(path)!, path);
            }

            return path.Replace('\\', '/');
        }

        matcher.AddIncludePatterns(paths.Where(x => !x.StartsWith("!")).Select(PathFixup));
        matcher.AddExcludePatterns(
            paths.Where(x => x.StartsWith("!")).Select(x => x[1..]).Select(PathFixup)
        );

        return matcher
            .GetResultsInFullPath(cd)
            .Concat(
                paths
                    .Select(x => x.StartsWith('!') ? x[1..] : x)
                    .Where(Path.IsPathFullyQualified)
                    .Select(Path.GetPathRoot)
                    .Where(x => x is not null)
                    .Distinct()
                    .SelectMany(x => matcher.GetResultsInFullPath(x!))
            )
            .Concat(paths.Where(File.Exists))
            .Select(x => Path.GetFullPath(x).Replace('\\', '/'))
            .Distinct()
            .ToArray();
    }
}
