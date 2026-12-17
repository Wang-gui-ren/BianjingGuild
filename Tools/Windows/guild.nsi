Unicode true
RequestExecutionLevel user
ManifestDPIAware true
SetCompressor /SOLID lzma
SetCompressorDictSize 32
SetDatablockOptimize on
!include "MUI2.nsh"
!include "x64.nsh"
!include "LogicLib.nsh"
!include "size.nsh"
!define UNKEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\BianjingGuild"
!define PRODUCT "汴京行会"
!define AUTHOR "zixiao_yang"
!define VERSION "1.0"
Name "${PRODUCT}"
Caption "汴京行会  /  安装"
UninstallCaption "汴京行会  /  卸载"
OutFile "汴京行会_1.0_Windows_x64_安装包.exe"
InstallDir "$LOCALAPPDATA\Programs\BianjingGuild"
InstallDirRegKey HKCU "${UNKEY}" "InstallLocation"
BrandingText "汴京行会   ·   作者  zixiao_yang"
VIProductVersion "1.0.0.0"
VIAddVersionKey /LANG=2052 "ProductName" "汴京行会"
VIAddVersionKey /LANG=2052 "FileDescription" "汴京行会 · Windows 64 位安装程序"
VIAddVersionKey /LANG=2052 "CompanyName" "${AUTHOR}"
VIAddVersionKey /LANG=2052 "Author" "${AUTHOR}"
VIAddVersionKey /LANG=2052 "LegalCopyright" "© 2026  zixiao_yang"
VIAddVersionKey /LANG=2052 "ProductVersion" "1.0.0.0"
VIAddVersionKey /LANG=2052 "FileVersion" "1.0.0.0"
!define MUI_ICON "guild.ico"
!define MUI_UNICON "guild.ico"
!define MUI_WELCOMEFINISHPAGE_BITMAP "quay.bmp"
!define MUI_UNWELCOMEFINISHPAGE_BITMAP "quay.bmp"
!define MUI_WELCOMEFINISHPAGE_BITMAP_STRETCH "FitControl"
!define MUI_UNWELCOMEFINISHPAGE_BITMAP_STRETCH "FitControl"
!define MUI_TEXTCOLOR "173E41"
!define MUI_BGCOLOR "FFFCF5"
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TITLE "欢迎来到汴京"
!define MUI_WELCOMEPAGE_TEXT "《汴京行会》是一款供 2 至 4 人同屏或局域网联机的三维经营桌游。$\r$\n$\r$\n从柳陌田庄到虹桥市集，合力交货，再到宣德楼前一争高下。$\r$\n$\r$\n版本  1.0    /    Windows 64 位$\r$\n作者  zixiao_yang$\r$\n$\r$\n本程序仅为当前用户安装游戏。"
!insertmacro MUI_PAGE_WELCOME
!define MUI_DIRECTORYPAGE_TEXT_TOP "请选择一个新的或空的文件夹来安装《汴京行会》。游戏将添加到开始菜单，存档和设置会保留在当前用户账户中。"
!define MUI_PAGE_CUSTOMFUNCTION_LEAVE VerifyLocation
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_TITLE "汴京行会已安装"
!define MUI_FINISHPAGE_TEXT "首次游玩，建议在主菜单选择「入门试局」，跟着行商做成第一单。$\r$\n$\r$\n你也可以从开始菜单打开《汴京行会》。"
!define MUI_FINISHPAGE_RUN "$INSTDIR\Guild.exe"
!define MUI_FINISHPAGE_RUN_TEXT "启动汴京行会"
!define MUI_FINISHPAGE_SHOWREADME
!define MUI_FINISHPAGE_SHOWREADME_TEXT "创建桌面快捷方式"
!define MUI_FINISHPAGE_SHOWREADME_FUNCTION AddDesktopShortcut
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!define MUI_FINISHPAGE_TITLE "汴京行会已卸载"
!define MUI_FINISHPAGE_TEXT "游戏程序已移除。你的本地存档和设置仍保留在当前用户账户中。"
!insertmacro MUI_UNPAGE_FINISH
!insertmacro MUI_LANGUAGE "SimpChinese"

Function .onInit
  ${IfNot} ${RunningX64}
    MessageBox MB_OK|MB_ICONSTOP "本游戏需要 64 位 Windows 系统。" /SD IDOK
    Abort
  ${EndIf}
  SetRegView 64
  SetShellVarContext current
FunctionEnd

Function VerifyLocation
  ReadRegStr $0 HKCU "${UNKEY}" "InstallLocation"
  StrCmp $0 "" notregistered
  StrCmp $0 "$INSTDIR" registered
  IfFileExists "$0\Uninstall.exe" alreadyinstalled notregistered
registered:
  IfFileExists "$INSTDIR\Uninstall.exe" good
notregistered:
  FindFirst $1 $2 "$INSTDIR\*.*"
loop:
  StrCmp $2 "" done
  StrCmp $2 "." advance
  StrCmp $2 ".." advance
  FindClose $1
  MessageBox MB_OK|MB_ICONEXCLAMATION "所选文件夹已有其他文件。请指定一个新的空文件夹，避免覆盖现有内容。" /SD IDOK
  Abort
advance:
  FindNext $1 $2
  Goto loop
done:
  FindClose $1
  Goto good
alreadyinstalled:
  MessageBox MB_OK|MB_ICONEXCLAMATION "已在 $0 安装过游戏。请使用原安装位置，或卸载后再更改目录。" /SD IDOK
  Abort
good:
FunctionEnd

Function AddDesktopShortcut
  SetOutPath "$INSTDIR"
  IfFileExists "$DESKTOP\汴京行会.lnk" done
  CreateShortCut "$DESKTOP\汴京行会.lnk" "$INSTDIR\Guild.exe" "" "$INSTDIR\guild.ico" 0 SW_SHOWNORMAL "" "汴京行会  ·  zixiao_yang"
  WriteRegDWORD HKCU "${UNKEY}" "DesktopLink" 1
done:
FunctionEnd

Section "汴京行会" Main
  Call VerifyLocation
  SetOutPath "$INSTDIR"
  SetOverwrite on
  File /r "..\..\Build\Play\*.*"
  File "guild.ico"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  WriteRegStr HKCU "${UNKEY}" "DisplayName" "${PRODUCT}"
  WriteRegStr HKCU "${UNKEY}" "Publisher" "${AUTHOR}"
  WriteRegStr HKCU "${UNKEY}" "DisplayVersion" "${VERSION}"
  WriteRegStr HKCU "${UNKEY}" "DisplayIcon" "$INSTDIR\guild.ico"
  WriteRegStr HKCU "${UNKEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "${UNKEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  WriteRegStr HKCU "${UNKEY}" "QuietUninstallString" '"$INSTDIR\Uninstall.exe" /S'
  WriteRegDWORD HKCU "${UNKEY}" "NoModify" 1
  WriteRegDWORD HKCU "${UNKEY}" "NoRepair" 1
  WriteRegDWORD HKCU "${UNKEY}" "EstimatedSize" ${DISKSIZE}
  IfFileExists "$SMPROGRAMS\汴京行会.lnk" skipLink
  CreateShortCut "$SMPROGRAMS\汴京行会.lnk" "$INSTDIR\Guild.exe" "" "$INSTDIR\guild.ico" 0 SW_SHOWNORMAL "" "汴京行会  ·  zixiao_yang"
  WriteRegDWORD HKCU "${UNKEY}" "MenuLink" 1
skipLink:
  IfSilent 0 +2
  Call AddDesktopShortcut
SectionEnd

Function un.onInit
  SetRegView 64
  SetShellVarContext current
  ReadRegStr $0 HKCU "${UNKEY}" "InstallLocation"
  StrCmp $0 "$INSTDIR" verified
  MessageBox MB_ICONSTOP|MB_OK "安装路径不匹配。请从 Windows 已安装应用中选择《汴京行会》卸载。" /SD IDOK
  Abort
verified:
FunctionEnd
Section "Uninstall"
  !include "payload-remove.nsh"
  ReadRegDWORD $0 HKCU "${UNKEY}" "MenuLink"
  StrCmp $0 "1" 0 +2
  Delete "$SMPROGRAMS\汴京行会.lnk"
  ReadRegDWORD $0 HKCU "${UNKEY}" "DesktopLink"
  StrCmp $0 "1" 0 +2
  Delete "$DESKTOP\汴京行会.lnk"
  Delete "$INSTDIR\guild.ico"
  Delete "$INSTDIR\Uninstall.exe"
  DeleteRegKey HKCU "${UNKEY}"
  RMDir "$INSTDIR"
SectionEnd

