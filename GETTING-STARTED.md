# Wacom Ink SDK for PDF - Windows

- [Wacom Ink SDK for PDF - Windows](#wacom-ink-sdk-for-pdf---windows)
  - [Setting up the sample application](#setting-up-the-sample-application)
    - [How to use](#how-to-use)
    - [Adding the Wacom NuGet feed](#adding-the-wacom-nuget-feed)
    - [Opening and building the solution](#opening-and-building-the-solution)
  - [Installation](#installation)
  - [Licensing](#licensing)
    - [Setting up the license](#setting-up-the-license)
  - [Operating the sample application](#operating-the-sample-application)
    - [Document / Page](#document--page)
    - [FormFields](#formfields)
    - [CheckBox And Radio Button](#checkbox-and-radio-button)
    - [Signature](#signature)
    - [Text Search](#text-search)
    - [Annotation](#annotation)


The **Wacom Ink SDK for PDF** (PDF SDK) seamlessly integrates secure, biometric-powered PDF signing into any customer workflow. It is built for solution providers who need full control over their document processes.

- Accurate & Secure PDF Signing - Embeds biometric data directly into signed documents for a legally robust and tamper-evident signing experience
- Complete Document Lifecycle Ownership - Deploys entirely on your own infrastructure. Own your data end to end, with no dependency on external servers
- Beyond Signatures - Support for form filling and document annotation — everything needed to handle the full PDF interaction lifecycle in one SDK
- Advanced Signing Support - Built-in developer support for HSM, Smart Card, and Remote Digital Signature — ready for enterprise-grade signing requirements.

## Setting up the sample application

### How to use

Download the SDK from https://developer.wacom.com/developer-dashboard

- Log in using your Wacom ID
- Select **Downloads for PDF** within Download SDKs
- Select **More info** within **PDF SDK for Windows**
- Accept the End User License Agreement
- Copy the access token shown on the page

The SDK is delivered as the `Wacom.PDF.Lib` NuGet package, from Wacom's NuGet feed. The access token gives you access to this feed. The same page also explains how to generate your evaluation or commercial license.
<!-- TODO: confirm the Dashboard steps and wording once the PDF SDK page is live -->

### Adding the Wacom NuGet feed

Add the Wacom NuGet feed as a package source, using your access token.
<!-- TODO: confirm the feed URL and credential format with the PO before release -->

In Visual Studio:

1. Select **Tools** > **NuGet Package Manager** > **Package Manager Settings**.
2. Select **Package Sources**, then select the add (**+**) button.
3. Set **Name** to `Wacom` and **Source** to `https://nuget.wacom.com/nuget/v3/index.json`, then select **Update** and **OK**.
4. When Visual Studio first restores from the feed, it asks for credentials. Enter `token` as the user name and your access token as the password.

Alternatively, from a command prompt:

```bat
dotnet nuget add source https://nuget.wacom.com/nuget/v3/index.json --name Wacom --username token --password <ACCESS_TOKEN>
```

Replace `<ACCESS_TOKEN>` with your access token. The token gives access to your Wacom account's packages, so do not commit it to source control.

### Opening and building the solution

- Clone or download this sample repository.
- Open `PdfDemoSamples.sln` in Visual Studio 2026 (or later).
- Let Visual Studio restore the NuGet packages referenced in `PdfDemo.csproj`, in particular `Wacom.PDF.Lib`, `System.Drawing.Common` and `ColorFontPickerWPF`. If the `Wacom.PDF.Lib` package cannot be resolved, check that the Wacom feed has been added, as described in [Adding the Wacom NuGet feed](#adding-the-wacom-nuget-feed).
- Select the `x64` or `x86` target platform and build the solution. `AnyCPU` is not supported, as the SDK contains native components.
- Add your license, as described in [Setting up the license](#setting-up-the-license), then run the `PdfDemo` project.

## Installation

The sample application requires:

- Windows 11
- Visual Studio 2026 (or later) with the **.NET desktop development** workload installed
- .NET 10 SDK (the project targets `net10.0-windows10.0.17763.0`)

No separate SDK installer is needed — the SDK itself is delivered as the `Wacom.PDF.Lib` NuGet package referenced by `PdfDemo.csproj`, and is restored automatically when the solution is built (see [Opening and building the solution](#opening-and-building-the-solution)).

## Licensing

A valid license is needed to use the Wacom Ink SDK for PDF. Without one, calls into the SDK throw an `InvalidLicenseException`.

The license is supplied as a JWT text string, and is either:

- An evaluation license, which adds an "Evaluation" watermark to the documents that the SDK opens
- A commercial license

### Setting up the license

The PDF SDK is provided as part of a bundle with the **Wacom Ink SDK for signatures** and the **Wacom Ink SDK for multi-display**. It is not available as an independent product.

- **Evaluation license:** on the [License keys](https://developer.wacom.com/en-us/developer-dashboard/license-keys) page of the Developer Dashboard, select **Generate Evaluation License** for the Wacom Ink SDK for signatures **or** the Wacom Ink SDK for multi-display. This license includes the full PDF SDK.
- **Commercial license:** contact your regional Wacom Sales representative, through https://developer.wacom.com/.

Once you have a valid license, add it to the sample application:

1. Create a file called `License.txt` in the `Resource` folder of the project.
2. Paste the license string into the file. The file must contain only the license string.

`Resource/License.txt` is excluded from source control by `.gitignore`. `PdfDemo.csproj` copies it to the output folder when the solution is built.

Each sample in the `Samples` folder reads the license from this file and applies it, for example in [`Samples/PDF_OpenPdf.cs`](Samples/PDF_OpenPdf.cs):

```csharp

	string license = File.ReadAllText("Resource/License.txt");
	pdfSdkEngine.setLicense(license);

```

If the license is invalid or has expired, `setLicense()` throws an `InvalidLicenseException`.

Now you may use any of the API functions, calling them directly from the `PDFEngine` object. You can see these functions in more detail [on our developer documentation site here.](https://developer-docs.wacom.com/docs/sdk-for-pdf/api/)

## Operating the sample application

When you run the `PdfDemo` project, the main window opens with a PDF file picker at the top and a set of tabs below it, each demonstrating a different area of the SDK.

To use the sample application:

1. Select a PDF file using the **...** button next to **File Pdf** at the top of the window. If the PDF has a password, enter it in **Pwd**.
2. Choose the tab for the feature you want to try, fill in the relevant fields (page number, coordinates, field names, etc.) and click the corresponding button.
3. Output is written next to the running executable, in an `output` subfolder, and results/log messages for each operation are shown in the log panel at the bottom of the window. Use **Clean Log** to clear it.

### Document / Page

Open a PDF (optionally password-protected), and retrieve document info, number of pages, page rotation, page sizes, file permissions and hash information; render pages to PNG images; repair a damaged PDF.

![The Document / Page tab of the sample application](media/document-page.png)

### FormFields

Read all AcroForm fields in a document; add, update or remove text fields and date fields.

![The FormFields tab of the sample application](media/formfields.png)

### CheckBox And Radio Button

Add or update checkbox and radio button form fields.

![The CheckBox And Radio Button tab of the sample application](media/checkbox-radio-button.png)

### Signature

Read existing digital signatures; sign a document against a new or existing signature field, either with the bundled demo `.p12` certificate or with a certificate from the Windows certificate store.

![The Signature tab of the sample application](media/signature.png)

### Text Search

Search for text within the document, with case-sensitive and whole-word options.

![The Text Search tab of the sample application](media/text-search.png)

### Annotation

Read existing annotations and sticky notes; add freehand ink annotations or sticky notes; remove annotations.

![The Annotation tab of the sample application](media/annotation.png)

For a full breakdown of the sample application, please consult the dedicated section of our Developer Documentation page [here.](https://developer-docs.wacom.com/docs/sdk-for-pdf/overview)