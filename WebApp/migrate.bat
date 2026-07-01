cd "C:\Anton\UAM\TFS\WebApp\Branches\Release_2.2.1\WebApp"
copy /y *.aspx ..\web\
copy /y *.vb ..\web\
copy /y *.asmx ..\web\
copy /y *.master ..\web\

copy /y controls\*.ascx ..\web\controls\
copy /y controls\*.vb ..\web\controls\
copy /y controls\*.asmx ..\web\controls\ 

copy /y popup_pages\*.aspx ..\web\popup_pages\
copy /y popup_pages\*.vb ..\web\popup_pages\
copy /y popup_pages\scripts\*.js ..\web\popup_pages\scripts\

copy /y scripts\*.js ..\web\scripts

copy /y css\*.css ..\web\css\
copy /y handler\*.ashx ..\web\handler\

xcopy help ..\web\help /E /H /I /Y
xcopy images ..\web\images /E /H /I /Y
xcopy reports ..\web\reports /E /H /I /Y

copy /y app_code\business_logic\*.vb ..\BL\business_logic\
copy /y app_code\data_access\*.vb ..\BL\data_access\
copy /y app_code\deployment\*.vb ..\BL\deployment\
copy /y app_code\overrides\*.vb ..\BL\overrides\

copy /y app_globalresources\*.resx ..\AppResources\

rem replace all codefile= with codebehind=