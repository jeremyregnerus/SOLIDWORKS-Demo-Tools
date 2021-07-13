Imports System.IO
Imports SolidWorks.Interop.swdocumentmgr
Imports SolidWorks.Interop.sldworks
Imports SolidWorks.Interop.swconst

Module Module1

    Const sLicenseKey As String = "Tesla:swdocmgr_general-11785-02051-00064-33793-08629-34307-00007-27528-59202-18817-54821-51556-57480-21921-02054-00892-28736-42462-13948-17355-12023-24182-38224-45517-00389-24632-23146-49876-23260-24676-25188-7,swdocmgr_xml-11785-02051-00064-33793-08629-34307-00007-64512-20650-35592-27977-43672-35447-11509-40966-04634-57281-46366-40148-54932-52141-23692-38224-45517-00389-24632-23146-49876-23260-24676-25188-7"
    Dim swClassFact As SwDMClassFactory = Nothing
    Dim swDocMgr As SwDMApplication4 = Nothing
    Dim swApp As SldWorks

    Sub Main()
        RenameFiles("D:\Desktop\NEMO SW")
    End Sub

    Sub InitDocMgr()
        Try
            swClassFact = CreateObject("SwDocumentMgr.SwDMClassFactory")
            swDocMgr = swClassFact.GetApplication(sLicenseKey)

            If swDocMgr Is Nothing Then
                MsgBox("failed to initiate doc manager")
            End If

        Catch ex As Exception

        End Try
    End Sub

    Function OpenDoc(sDocFileName As String, blnReadOnly As Boolean) As SwDMDocument25
        Try

            Dim nDocType As Integer = -1
            Dim nRetVal As Integer = -1

            If System.IO.File.Exists(sDocFileName) Then
                ' Determine type of SOLIDWORKS file based on file extension
                Dim sExt As String = Path.GetExtension(sDocFileName).ToLower
                Select Case sExt
                    Case ".sldprt"
                        nDocType = SwDmDocumentType.swDmDocumentPart
                    Case ".sldasm"
                        nDocType = SwDmDocumentType.swDmDocumentAssembly
                    Case ".slddrw"
                        nDocType = SwDmDocumentType.swDmDocumentDrawing
                    Case Else
                        ' Not a SOLIDWORKS file
                        nDocType = SwDmDocumentType.swDmDocumentUnknown
                        ' So cannot open
                        Return Nothing
                End Select

                Dim swDoc As SwDMDocument25 = swDocMgr.GetDocument(sDocFileName, nDocType, blnReadOnly, nRetVal)
                If Not IsNothing(swDoc) Then
                    Return swDoc
                Else
                    Return Nothing
                End If
            End If

            Return Nothing

        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Sub RenameFiles(sDir As String)
        Try
            InitDocMgr()

            swApp = GetObject("", "SldWorks.Application")

            Dim MyFiles As New Collection

            Dim MyDir As New DirectoryInfo(sDir)
            For Each MyFile As FileInfo In MyDir.GetFiles()
                Dim sName As String = GetName(MyFile.FullName)
                If Not sName = "" Then
                    MyFiles.Add(sName, MyFile.Name.ToLower)
                    MyFile.MoveTo(sName)
                End If
            Next

            For Each MyFile As FileInfo In MyDir.GetFiles()
                UpdateReferences(MyFile.FullName, MyFiles)
            Next

        Catch ex As Exception

        End Try

    End Sub

    Function GetName(sDocFileName As String) As String

        Try
            Dim sReturn As String = ""

            Dim swDoc As SwDMDocument25 = OpenDoc(sDocFileName, True)

            If swDoc IsNot Nothing Then
                Dim sDesc As String = swDoc.GetCustomProperty2("Description", "")
                Dim sNum As String = swDoc.GetCustomProperty2("Number", "")
                If Not sNum = "" And sDesc <> "" Then
                    sReturn = Path.GetDirectoryName(sDocFileName) & "\" & sNum & " " & sDesc & Path.GetExtension(sDocFileName)
                End If
            End If

            Return sReturn
        Catch ex As Exception
            Return ""
        End Try
    End Function

    Sub UpdateReferences(sFileName As String, MyFiles As Collection)
        Try
            If File.Exists(sFileName) Then
                Dim vDepend As Object = swApp.GetDocumentDependencies2(sFileName, False, True, False)
                If vDepend IsNot Nothing Then
                    For i As Integer = 0 To (UBound(vDepend) - 1) / 2
                        Dim sFullName As String = vDepend(2 * i + 1)
                        Dim sKey As String = Path.GetFileName(sFullName).ToLower
                        If MyFiles.Contains(sKey) Then
                            Dim sDestination As String = MyFiles(sKey)
                            swApp.ReplaceReferencedDocument(sFileName, sFullName, sDestination)
                        End If
                    Next
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub

End Module
