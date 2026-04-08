app.controller('ListAllUnit', function (readParameters, $scope, $http) {
    $scope.Remove = function (u, Title, Message, Button) {
        swal({
            title: Title,
            text: Message,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: Button,
            closeOnConfirm: true
        }, function (isconfirm) {
            if (isconfirm) {
                $http.get("/web/Unit/DeleteUnit", {
                    params: { "u": u, "s": $scope.SectionId }
                }).then(function (result) {
                    setTimeout(function () {
                        if (result.data.type === "Error") {
                            swal({
                                title: result.data.title,
                                text: result.data.message,
                                type: "error",
                                showCancelButton: false,
                                confirmButtonColor: "#EF5350",
                                confirmButtonText: "Ok",
                                closeOnConfirm: false
                            });
                        }
                        else if (result.data.type === "Success") {
                            swal({
                                title: result.data.title,
                                text: result.data.message,
                                type: "success",
                                showCancelButton: false,
                                confirmButtonColor: "#66BB6A",
                                confirmButtonText: "Ok",
                                cancelButtonText: result.data.cancel,
                                closeOnConfirm: false
                            }, function () {
                                window.location.href = result.data.url;
                            });
                        }
                    }, 500);
                }).catch(function (result) {
                    swal({
                        title: result.data.title,
                        text: result.data.message,
                        type: "error",
                        showCancelButton: false,
                        confirmButtonColor: "#EF5350",
                        confirmButtonText: "Ok",
                        cancelButtonText: result.data.cancel,
                        closeOnConfirm: false
                    });
                });
            }
        });
    };
    $scope.Edit = function (u) {
        window.location.href = "/web/unit/teacher/edit?s=" + $scope.SectionId + "&u=" + u;
    };
    $scope.Redirect = function (s, u) {
        window.location.href = "/web/unit/teacher/add?s=" + s + "&pu=" + u;
    };
});
app.controller('UnitContents', function (readParameters, $scope, $http) {
    $scope.root = [];
    $scope.listContentUnit = [];
    $scope.lisContentUnitHistory = [];
    $scope.options = { 'mode': 'view', 'item': '' };
    $scope.urltoedit = '';
    $scope.itsview = function () {
        return $scope.options.mode === 'view' ? true : false;
    };
    $scope.openUrl = function (url, type) {
        if (type != "Url")
            return;
        if (url != "" && url != null) {
            if (!url.includes('http') || !url.includes('www')) {
                url = '//' + url;
            }
            window.open(url, '_blank');
        }
    };
    $scope.editmodeon = function (item) {
        if (item !== null || item !== undefined || item !== '') {
            $scope.options.mode = 'edit';
            $scope.options.item = item;
        }
    };
    $scope.editmodeoff = function () {
        $scope.options.mode = 'view';
        $scope.options.item = '';
    };
    $scope.getdirection = function () {
        var chardirection = "";
        if ($scope.lisContentUnitHistory !== null || $scope.lisContentUnitHistory !== undefined) {
            for (var i = 0; i < $scope.lisContentUnitHistory.length; i++) {
                chardirection += $scope.lisContentUnitHistory[i].Name;
                if (i < $scope.lisContentUnitHistory.length - 1) {
                    chardirection += '/';
                }
            }
        }
        var listchars = chardirection.split('');
        var sizedirection = listchars.length;
        if (sizedirection > 40) {
            var listchars1 = chardirection.split('/');
            var sizedirection1 = listchars1.length;
            if (sizedirection1 > 40) {
                var listchar2 = listchars1[sizedirection1 - 1].substring(0, 25);
                chardirection = '.../' + listchars1[sizedirection1 - 1] + '...';
            }
            else
                chardirection = '.../' + listchars1[sizedirection1 - 1];
        }
        return chardirection;
    };
    $scope.getJsonContent = function (content) {
        var tempo = $.parseJSON(content);
        if (tempo.LstUnits !== null) {
            setTimeout(function () {
                $(".col-lg-3 div ul li a i.current").parent()[0].click()
            }, 1);
        }
        return tempo;
    };

    $scope.setCurrent = function (id, element) {
        $(".col-lg-3 div ul li a i.current").removeClass("current");
        $(element.target).addClass("current");
        $http({
            method: 'POST',
            url: `/web/unit/${readParameters.get('s')}/actual/${id}/set`,
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
        }).catch(function (result) {
        }).finally(function () {
        });
    };

    $scope.setCurrentContent = function (content, id) {
        if (id === null || id === undefined)
            return;
        var tempo = $.parseJSON(content);
        var tempo2 = null;
        for (var i = 0; i < tempo.length; i++) {
            if (tempo[i].UnitId === id) {
                tempo2 = tempo[i];
                break;
            }
        }
        $scope.lisContentUnitHistory.push(tempo2);
        $scope.listContentUnit = tempo2;
    };
    $scope.setCurrentContent2 = function (content, id) {
        $scope.lisContentUnitHistory.push(content);
        $scope.listContentUnit = content;
    };
    $scope.setCurrentContentUsingPanel = function (content, id) {
        if (id === null || id === undefined)
            return;
        var tempo = $.parseJSON(content);
        $scope.lisContentUnitHistory = [];
        $scope.lisContentUnitHistory.push(tempo);
        $scope.listContentUnit = tempo;
    };
    $scope.getContentBefore = function () {
        if ($scope.lisContentUnitHistory !== null && $scope.lisContentUnitHistory !== undefined) {
            var cont = $scope.lisContentUnitHistory.length - 2;
            if (cont < 0)
                return;
            var lastindex = cont < 0 ? 0 : cont;
            $scope.listContentUnit = $scope.lisContentUnitHistory[lastindex];
            $scope.lisContentUnitHistory.splice($scope.lisContentUnitHistory.length - 1, 1);
        }
    };
    $scope.loadFile = function (src, name, unidad) {
        if (src === undefined || src === '')
            return;
        type = src.split(".")[src.split(".").length - 1].toUpperCase();
        document.getElementById("sectionviewer").style.display = "block";
        var viewer = document.getElementById("fileviewerImg");
        $('#unidadname').text(unidad);
        $('#seccionNamFile').text(name);
        document.getElementById("seccionNormal").style.display = "none";
        viewer.style.display = "none";
        var icon = document.getElementById("icon-file");

        switch (type) {
            case "JPG": case "PNG": case "BMP": case "JPEG": case "GIF": case "SVG":
                viewer = document.getElementById("fileviewerImg");
                viewer.style.display = "block";
                viewer.setAttribute("src", src);
                icon.className = "icmn-file-picture";
                break;
            case "PDF":
                viewer = document.getElementById("fileviewerPDF");
                viewer.style.display = "block";
                if (src.includes('/archivos/')) {
                    src = window.location.origin + src;
                }
                viewer.setAttribute("src", src);
                icon.className = "icmn-file-pdf";
                break;
            case "DOC": case "DOCX": case "XLS": case "XLSX": case "PPT": case "PPTX":
                viewer = document.getElementById("fileviewerOffice");
                viewer.style.display = "block";

                if (src.includes('/archivos/')) {
                    src = window.location.origin + src;
                }
                viewer.setAttribute("src", "https://view.officeapps.live.com/op/embed.aspx?src=" + src);
                switch (type) {
                    case "DOC": case "DOCX": icon.className = "icmn-file-word"; break;
                    case "XLS": case "XLSX": icon.className = "icmn-file-excel"; break;
                    case "PPT": case "PPTX": icon.className = "icmn-file-openoffice"; break;
                }
                break;
            case "MP3": case "OGG": case "WAV":
                viewer = document.getElementById("fileviewerAudio");
                viewer.style.display = "block";
                viewer.children[0].children[0].setAttribute("src", src);
                viewer.children[0].children[0].load();
                viewer.children[0].style.cssText = "position:absolute;top:0px;bottom:0px;left:0px;right:0px;margin:auto;";
                viewer.children[0].className = "audiojs";
                viewer.style.display = "block";
                icon.className = "icmn-file-music";
                break;
            case "MP4":
                viewer = document.getElementById("fileviewerVideo");
                viewer.children[0].children[0].setAttribute("src", src);
                viewer.children[0].load();
                viewer.style.display = "block";
                icon.className = "icmn-file-video";
                break;
            case "TXT":
                viewer = document.getElementById("fileviewer");
                viewer.setAttribute("src", src);
                viewer.style.display = "block";
                icon.className = "icmn-file-text2";
                break;
            case "ZIP": case "RAR": case "7ZIP":
                icon.className = "icmn-file-zip";
                window.open(src);
                break;
            default:
                document.getElementById("seccionNormal").style.display = "block";
                viewer.style.display = "block";
                src = src.replace("/archivos/", "");
                window.open(src, '_blank');
        }
    };
    $scope.openYT = function (src, name, unidad) {
        if (src === undefined || src === '')
            return;
        document.getElementById("sectionviewer").style.display = "block";
        var viewer = document.getElementById("fileviewerImg");
        $('#unidadname').text(unidad);
        $('#seccionNamFile').text(name);
        document.getElementById("seccionNormal").style.display = "none";
        viewer.style.display = "none";
        var icon = document.getElementById("icon-file");
        viewer = document.getElementById("youtubeviewer");
        viewer.setAttribute("src", "https://www.youtube.com/embed/" + $scope.YouTubeGetID(src));
        viewer.style.display = "block";
        icon.className = "icmn-youtube";
    };
    $scope.YouTubeGetID = function (url) {
        if (url == null)
            return "";
        var ID = '';
        url = url.replace(/(>|<)/gi, '').split(/(vi\/|v=|\/v\/|youtu\.be\/|\/embed\/)/);
        if (url[2] !== undefined) {
            ID = url[2].split(/[^0-9a-z_\-]/i);
            ID = ID[0];
        }
        else
            ID = "";
        return ID;
    };

    $scope.unitId = readParameters.get("u");
});