app.controller('Index', function (readParameters, $scope, $http) {

    _app.functions.googleKeys();

    var compare = function (a, b) {
        if (a.name < b.name)
            return -1;
        if (a.name > b.name)
            return 1;
        return 0;
    }

    $scope.loadUnits = function () {
        $scope.units = null;
        $http({
            method: 'GET',
            url: `/web/unit/${$scope.sectionId}/get`,
            params: { s: $scope.sectionId }
        }).then(function (result) {
            $scope.units = result.data;
            setTimeout(function () {
                $scope.$apply();
                for (var i = 0; i < $scope.units.length; i++) {
                    new Sortable($(`.${$scope.units[i].id}`)[0], {
                        animation: 150,
                        onEnd: function (evt) {
                            if (evt.oldIndex === evt.newIndex) return;

                            var contents = evt.from.children;
                            var unitId = evt.from.className;
                            var params = [];

                            for (var j = 0; j < contents.length; j++) {
                                params.push({ "id": contents[j].id, "index": j });
                            }

                            $http({
                                method: 'POST',
                                url: `/web/unit/contenidos/orden/guardar`,
                                data: _app.functions.toFormData({
                                    "list": params,
                                    "unitId": unitId,
                                    "sectionId": $scope.sectionId
                                }),
                                headers: { 'Content-Type': undefined }
                            });
                        }
                    });
                }
            }, 1);

        }).catch(function () {
            $scope.units = [];
        });
    };

    $scope.showLoader = function () {
        var loader = document.getElementById("loader");
        loader.style.height = loader.parentNode.getBoundingClientRect().height + "px";
        loader.style.width = loader.parentNode.getBoundingClientRect().width + "px";
        loader.style.marginTop = "-" + loader.parentNode.getBoundingClientRect().height + "px";
        loader.style.display = "block";
    };

    $scope.hideLoader = function () {
        var loader = document.getElementById("loader");
        loader.style.display = "none";
    };

    //unit
    {
        $scope.addUnit = function () {
            $scope.view = 4;
            $scope.unit = {
                id: null,
                name: '',
                valid: false,
                sectionId: $scope.sectionId,
            };
        };

        $scope.validateUnit = function () {
            $scope.unit.valid = true;
            if ($scope.unit.name == '' || $scope.unit.name == undefined) {
                $scope.unit.valid = false;
            }
        };

        $scope.saveUnit = function () {
            $http({
                method: 'POST',
                url: `/web/unit/guardar`,
                data: _app.functions.toFormData($scope.unit),
                headers: { 'Content-Type': undefined }
            }).then(function (result) {
                _app.functions.alert('success', result.data.title, result.data.text);
                $scope.loadUnits();
            }).catch(function (result) {
                _app.functions.alert('error', result.data.title, result.data.text);
            }).finally(function () {
                $scope.view = 0;
            });
        };

        $scope.editUnit = function (unit) {
            $scope.view = 4;
            $scope.unit = {
                id: unit.id,
                name: unit.name,
                sectionId: $scope.sectionId
            };
        };

        $scope.deleteUnit = function (id, title, message, button) {
            swal({
                title: title,
                text: message,
                type: "warning",
                showCancelButton: true,
                confirmButtonColor: "#DD6B55",
                confirmButtonText: button,
                closeOnConfirm: true,
                showLoaderOnConfirm: true
            }, function (isconfirm) {
                if (isconfirm) {
                    $http({
                        method: 'POST',
                        url: `/web/unit/eliminar/${id}`,
                    }).then(function (result) {
                        swal({
                            title: result.data.title,
                            text: result.data.message,
                            type: "success",
                            showCancelButton: false,
                            confirmButtonColor: "#66BB6A",
                            confirmButtonText: "Ok",
                            cancelButtonText: result.data.cancel,
                            closeOnConfirm: false
                        });
                        $scope.loadUnits();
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

        $scope.cancelUnit = function () {
            $scope.view = 0;
            $scope.unit = null;
        };
    }

    //content    
    {
        $scope.addContent = function (unitId) {
            $scope.view = 1;
            $scope.content = {
                id: '',
                name: '',
                description: '',
                sectionId: $scope.sectionId,
                courseUnitId: unitId,
                valid: false
            };
        };

        $scope.loadContent = function (content) {
            $scope.view = 1;
            $scope.content = {
                id: content.id,
                name: content.name,
                description: content.description,
                sectionId: $scope.sectionId,
                courseUnitId: content.courseUnitId,
                valid: true
            };
        };

        $scope.validateContent = function () {
            $scope.content.valid = true;
            if ($scope.content.name == null || $scope.content.name == '') {
                $scope.content.valid = false;
            }
        };

        $scope.saveContent = function () {
            $(".course-container input").attr("disabled", true);
            $(".course-container button").attr("disabled", true);
            $(".course-container textarea").attr("disabled", true);

            $http({
                method: 'POST',
                url: `/web/unit/contenidos/guardar`,
                data: _app.functions.toFormData($scope.content),
                headers: { 'Content-Type': undefined }
            }).then(function (result) {
                _app.functions.alert('success', result.data.title, result.data.text);
                $scope.loadUnits();
            }).catch(function (result) {
                _app.functions.alert('error', result.data.title, result.data.text);
            }).finally(function () {
                $scope.view = 0;
                $(".course-container input").attr("disabled", false);
                $(".course-container button").attr("disabled", false);
                $(".course-container textarea").attr("disabled", false);
            });
        };

        $scope.deleteContent = function (id, title, message, button) {
            swal({
                title: title,
                text: message,
                type: "warning",
                showCancelButton: true,
                confirmButtonColor: "#DD6B55",
                confirmButtonText: button,
                closeOnConfirm: true
            }, function (isconfirm) {
                if (isconfirm) {
                    $http({
                        method: 'POST',
                        url: `/web/unit/contenidos/eliminar/${id}`,
                    }).then(function (result) {
                        swal({
                            title: result.data.title,
                            text: result.data.message,
                            type: "success",
                            showCancelButton: false,
                            confirmButtonColor: "#66BB6A",
                            confirmButtonText: "Ok",
                            cancelButtonText: result.data.cancel,
                            closeOnConfirm: false
                        });
                        $scope.loadUnits();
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

        $scope.cancelContent = function () {
            $scope.view = 0;
            $scope.content = null;
        };
    }

    //resource
    {
        $scope.class = function (resource) {
            if (resource.activity != 'unit' && resource.activity != 'Resource')
                return '';
            if (resource.type == 1)
                return 'icmn-link2';
            else {
                var extension = resource.url.split('.').slice(-1)[0].toLowerCase();
                switch (extension) {
                    case 'pdf': return 'icmn-file-pdf';
                    case 'doc':
                    case 'docx': return 'icmn-file-word';
                    case "xls":
                    case "xlsx": return "icmn-file-excel";
                    case "ppt":
                    case "pptx": return "icmn-file-openoffice";
                    case "jpg":
                    case "jpeg":
                    case "gif":
                    case "svg":
                    case "png": return "icmn-file-picture";
                    case "zip":
                    case "rar":
                    case "7zip":
                    case "tar": return "icmn-file-zip";
                    case "mp3": return "icmn-file-music";
                    case "mp4":
                    case "wmv":
                    case "avi": return "icmn-file-video";
                    default: return "icmn-file-text2";
                }
            }
        };

        $scope.addResource = function (contentId) {
            $scope.view = 2;
            $scope.resource = {
                id: '',
                contentId: contentId,
                name: '',
                activity: 'unit',
                valid: false,
                sectionId: $scope.sectionId,
                description: '',
                start: '',
                minutes: '',
                file: '',
                mode: '0',
                integration: '0'
            };
        };

        $scope.selectResource = function (activity) {

            if ($scope.resource.activity === activity)
                return;

            setTimeout(function () {
                $('input[name="integration"]')[1].click();
            }, 1);

            $scope.resource.activity = activity;

            $scope.resource.type = null;
            $scope.resource.url = null;
            $scope.resource.type = 0;
            $scope.resource.valid = false;
            $scope.resource.start = '';
            $scope.resource.minutes = '';
            $scope.resource.name = '';
            $scope.resource.description = '';
            $scope.resource.file = '';
            $scope.resource.integration = '0'
            $("#resourceFile").val(null);
            $("#resourceFileName").text('');
        };

        $scope.cancelResource = function () {
            $scope.resource = null;
            $scope.view = 0;
        };

        $scope.validateUrl = function (str) {
            var pattern = new RegExp('^(https?:\\/\\/)?' + // protocol
                '((([a-z\\d]([a-z\\d-]*[a-z\\d])*)\\.?)+[a-z]{2,}|' + // domain name
                '((\\d{1,3}\\.){3}\\d{1,3}))' + // OR ip (v4) address
                '(\\:\\d+)?(\\/[-a-z\\d%_.~+]*)*' + // port and path
                '(\\?[;&a-z\\d%_.~+=-]*)?' + // query string
                '(\\#[-a-z\\d_]*)?$', 'i'); // fragment locator
            return pattern.test(str);
        }

        $scope.validateResource = function () {

            if ($scope.resource.activity == 'unit' && $scope.resource.id == '')
                $("#resourceFile").prop("multiple", true);
            else
                $("#resourceFile").prop("multiple", false);

            if ($scope.resource == null)
                return;

            $scope.resource.start = $("#start").val();

            $scope.resource.valid = true;
            if ($scope.resource.name == null || $scope.resource.name == '') {
                $scope.resource.valid = false;
            }
            if ($scope.resource.activity == 'unit') {
                if ($scope.resource.type == 0) {
                    if ($scope.resource.file == null || $scope.resource.file == '') {
                        if ($scope.resource.id == '') {
                            $scope.resource.valid = false;
                        }
                        else {
                            if ($scope.resource.file != undefined && $scope.resource.file == "") {
                                $scope.resource.valid = false;
                            }
                        }
                    }
                }
                else {
                    if ($scope.resource.url == null || $scope.resource.url == '') {
                        $scope.resource.valid = false;
                    }
                }
            }
            if ($scope.resource.activity == 'reading') {
                if ($scope.resource.file == null || $scope.resource.file == '') {
                    if ($scope.resource.id == '')
                        $scope.resource.valid = false;
                }
                if ($scope.resource.description == null || $scope.resource.description == '') {
                    $scope.resource.valid = false;
                }
            }
            if ($scope.resource.activity == 'class') {
                if ($scope.resource.description == null || $scope.resource.description == '') {
                    $scope.resource.valid = false;
                }
                if ($scope.resource.start == null || $scope.resource.start == '') {
                    $scope.resource.valid = false;
                }
                if ($scope.resource.minutes == null || $scope.resource.minutes == '') {
                    $scope.resource.valid = false;
                }
                if (isNaN($scope.resource.minutes)) {
                    $scope.resource.valid = false;
                }
                if ($scope.resource.minutes < 1) {
                    $scope.resource.valid = false;
                }

                if ($scope.resource.integration != '0') {
                    if ($scope.resource.integration != '4') {
                        if ($scope.config.isValid == false) {
                            $scope.resource.valid = false;
                        }
                    }
                }
                else if ($scope.resource.url == '' || $scope.resource.url == null) {
                    $scope.resource.valid = false;

                }
            }
        };

        $scope.saveResource = function () {
            $(".course-container input").attr("disabled", true);
            $(".course-container button").attr("disabled", true);
            $scope.showLoader();

            if ($scope.resource.integration == '3' && $scope.resource.activity == 'class') {
                $scope.addEvent();
            } else {
                $http({
                    method: 'POST',
                    url: `/web/unit/recursos/guardar`,
                    data: _app.functions.toFormData($scope.resource),
                    headers: { 'Content-Type': undefined }
                }).then(function (result) {
                    swal({
                        title: result.data.title,
                        text: result.data.text,
                        type: "success",
                        showCancelButton: false,
                        confirmButtonColor: "#66BB6A",
                        confirmButtonText: "Ok",
                        closeOnConfirm: false
                    }, function () {
                        if ($scope.resource.activity != 'unit' || $scope.resource.activity != 'class')
                            window.location.href = result.data.url;
                    });
                }).catch(function (result) {
                    swal({
                        title: result.data.title,
                        text: result.data.text,
                        type: "error",
                        showCancelButton: false,
                        confirmButtonColor: "#EF5350",
                        confirmButtonText: "Ok",
                        closeOnConfirm: false
                    }, function () {
                        location.reload();
                    });
                }).finally(function () {
                    $scope.view = 0;
                    $(".course-container input").attr("disabled", false);
                    $(".course-container button").attr("disabled", false);
                    $scope.hideLoader();
                });
            }
        };

        $scope.editResource = function (resource) {
            if (resource.activity == 'exam')
                window.location.href = `/web/evaluations/AddEvaluation?s=${resource.sectionId}&e=${resource.id}`;
            else if (resource.activity == 'forum')
                window.location.href = `/web/forum/teacher/add?f=${resource.id}&s=${resource.sectionId}`;
            else if (resource.activity == 'homework')
                window.location.href = `/web/homework/teacher/add?h=${resource.id}&s=${resource.sectionId}`;
            else if (resource.activity == 'reading') {
                window.location.href = `/web/reading/add?r=${resource.id}&s=${resource.sectionId}`
            }
            else {
                $scope.view = 2;
                $scope.resource = {
                    id: resource.id,
                    contentId: resource.contentId,
                    name: resource.name,
                    activity: 'unit',
                    valid: true,
                    type: resource.type,
                    url: resource.url,
                    sectionId: $scope.sectionId
                };
            }
        };

        $("#resourceFile").on("change", function (e) {
            if (e.target.files.length == 0) {
                $scope.resource.file = '';
                $("#resourceFileName").text('');
            }
            else {
                $scope.resource.file = e.target.files;
                var text = '';

                for (var i = 0; i < e.target.files.length; i++) {
                    if (i != 0) { text += " ; " }
                    text += e.target.files[i].name;
                }
                $("#resourceFileName").text(text);
            }
            $scope.validateResource();
            setInterval(function () { $scope.$apply(); }, 1);
        });

        $('#start').click(function (e) {
            var input = $('.datepicker');
            input.trigger('input');
            input.trigger('change');
        });

        $("#start").on("dp.change", function (e) {
            if ($(e.target).val() === '') {
                $("#start").val(e.oldDate._i);
                $('#start').datetimepicker('hide');
            }
            else {
                $scope.resource.start = $(e.target).val();
                $scope.resource.classId = null;
                $scope.$apply();
                $scope.validateResource();
            }
            $scope.$apply();
        });

        $scope.clearFile = function () {
            $scope.resource.file = '';
            setInterval(function () { $scope.$apply(); }, 1);
            $("#resourceFileName").text('');
            $("#resourceFile").val(null);
        };

        $scope.deleteResource = function (resource, title, message, button) {
            if ($scope.resource.integration == '3' && resource.activity == 'class') {
                $scope.removeEvent(resource.googleId);
            }

            swal({
                title: title,
                text: message,
                type: "warning",
                showCancelButton: true,
                confirmButtonColor: "#DD6B55",
                confirmButtonText: button,
                closeOnConfirm: false,
                showLoaderOnConfirm: true
            }, function (isconfirm) {
                if (isconfirm) {
                    $http({
                        method: 'POST',
                        url: `/web/unit/recursos/${resource.activity}/eliminar/${resource.id}`,
                    }).then(function (result) {
                        swal({
                            title: result.data.title,
                            text: result.data.message,
                            type: "success",
                            showCancelButton: false,
                            confirmButtonColor: "#66BB6A",
                            confirmButtonText: "Ok",
                            cancelButtonText: result.data.cancel,
                            closeOnConfirm: true
                        });
                        $scope.loadUnits();
                    }).catch(function (result) {
                        swal({
                            title: result.data.title,
                            text: result.data.message,
                            type: "error",
                            showCancelButton: false,
                            confirmButtonColor: "#EF5350",
                            confirmButtonText: "Ok",
                            cancelButtonText: result.data.cancel,
                            closeOnConfirm: true
                        });
                    });
                }
            });
        };

        $scope.changeVisible = function (resource) {

            let visible = !resource.show;

            $http({
                method: 'POST',
                url: `/web/unit/recursos/${resource.activity}/visibilidad/${resource.id}/${visible}`,
            }).then(function (result) {
                resource.show = visible;
            }).catch(function (result) {
            });
        };

        $scope.back = function () {
            $scope.view = 0;
            $("#fileviewerVideo video")[0].pause();
            $("audio")[0].pause();
            $("#youtubeviewer").attr("src", "");
        };

        $scope.download = function (id) {
            src = `${window.location.origin}/web/unit/archivo/${id}`;
            window.open(src);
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

        $scope.detail = function (resource) {
            if (resource.activity == 'exam')
                window.location.href = `/web/evaluations/AddQuestions?e=${resource.id}&s=${resource.sectionId}`;
            else if (resource.activity == 'forum')
                window.location.href = `/web/forum/teacher/detail?f=${resource.id}&s=${resource.sectionId}`;
            else if (resource.activity == 'homework')
                window.location.href = `/web/homework/uploads?h=${resource.id}&s=${resource.sectionId}`;
            else if (resource.activity == 'class')
                window.location.href = `/web/conference/teacher?s=${resource.sectionId}`;
            else if (resource.activity == 'reading')
                window.open(`/web/reading/archivo/${resource.id}`, '_blank');
            else {
                if (resource.type == 1) {
                    if (resource.url != "" && resource.url != null) {
                        var url = resource.url;
                        if (!url.includes('http')) {
                            url = '//' + url;
                        }
                        if ($scope.YouTubeGetID(url) == '') {
                            window.open(url, '_blank');
                        }
                        else {

                            $scope.titleView = resource.name;

                            $scope.view = 3;

                            viewer = document.getElementById("fileviewerImg");
                            viewer.style.display = "none";
                            viewer = document.getElementById("fileviewerPDF");
                            viewer.style.display = "none";
                            viewer = document.getElementById("fileviewerOffice");
                            viewer.style.display = "none";
                            viewer = document.getElementById("fileviewerAudio");
                            viewer.style.display = "none";
                            viewer = document.getElementById("fileviewerVideo");
                            viewer.style.display = "none";
                            viewer = document.getElementById("fileviewer");
                            viewer.style.display = "none";
                            viewer = document.getElementById("youtubeviewer");
                            viewer.style.display = "none";

                            viewer = document.getElementById("youtubeviewer");
                            viewer.setAttribute("src", "https://www.youtube.com/embed/" + $scope.YouTubeGetID(url));
                            viewer.style.display = "block";
                        }
                    }
                }
                else {
                    var extension = resource.url.split('.').slice(-1)[0].toUpperCase();

                    $scope.titleView = resource.name;

                    $scope.view = 3;

                    viewer = document.getElementById("fileviewerImg");
                    viewer.style.display = "none";
                    viewer = document.getElementById("fileviewerPDF");
                    viewer.style.display = "none";
                    viewer = document.getElementById("fileviewerOffice");
                    viewer.style.display = "none";
                    viewer = document.getElementById("fileviewerAudio");
                    viewer.style.display = "none";
                    viewer = document.getElementById("fileviewerVideo");
                    viewer.style.display = "none";
                    viewer = document.getElementById("fileviewer");
                    viewer.style.display = "none";
                    viewer = document.getElementById("youtubeviewer");
                    viewer.style.display = "none";

                    var src = resource.url;

                    switch (extension) {
                        case "JPG": case "PNG": case "BMP": case "JPEG": case "GIF": case "SVG":
                            viewer = document.getElementById("fileviewerImg");
                            viewer.style.display = "block";
                            viewer.setAttribute("src", `${window.location.origin}/archivos/${resource.url}`);
                            break;
                        case "PDF":
                            viewer = document.getElementById("fileviewerPDF");
                            viewer.style.display = "block";
                            if (resource.url.includes("archivos")) {
                                src = `${window.location.origin}${resource.url}`;
                            }
                            else {
                                src = `${window.location.origin}/web/unit/archivo/${resource.id}`;
                            }
                            viewer.setAttribute("src", src);
                            break;
                        case "DOC": case "DOCX": case "XLS": case "XLSX": case "PPT": case "PPTX":
                            viewer = document.getElementById("fileviewerOffice");
                            viewer.style.display = "block";
                            viewer.setAttribute("src", "https://view.officeapps.live.com/op/embed.aspx?src=" + `${window.location.origin}/archivos/${resource.url}`);
                            break;
                        case "MP3": case "OGG": case "WAV":
                            viewer = document.getElementById("fileviewerAudio");
                            viewer.style.display = "block";
                            if (!src.includes('http')) {
                                src = `${window.location.origin}/archivos/${src}`;
                            }
                            viewer.children[0].children[0].setAttribute("src", src);
                            viewer.children[0].children[0].load();
                            viewer.children[0].style.cssText = "position:absolute;top:0px;bottom:0px;left:0px;right:0px;margin:auto;";
                            viewer.children[0].className = "audiojs";
                            viewer.style.display = "block";
                            break;
                        case "MP4":
                            viewer = document.getElementById("fileviewerVideo");
                            if (!src.includes('http')) {
                                src = `${window.location.origin}/archivos/${src}`;
                            }
                            viewer.children[0].children[0].setAttribute("src", src);
                            viewer.children[0].load();
                            viewer.style.display = "block";
                            break;
                        case "TXT":
                            viewer = document.getElementById("fileviewer");
                            viewer.setAttribute("src", src);
                            viewer.style.display = "block";
                            break;
                        case "ZIP": case "RAR": case "7ZIP":
                            if (!src.includes('http')) {
                                src = `${window.location.origin}/archivos/${src}`;
                            }
                            window.open(src);
                            $scope.view = 0;
                            break;
                        default:
                            viewer.style.display = "block";
                            if (!src.includes('http')) {
                                src = `${window.location.origin}/archivos/${src}`;
                            }
                            window.open(src, '_blank');
                            $scope.view = 0;
                    }
                }
            }
        };
    }

    //credentials
    {
        $scope.showModal = false;

        $scope.handleAuthClick = function () {
            $scope.isSignedIn = gapi.auth2.getAuthInstance().isSignedIn.get();
            $scope.checkSigninStatus($scope.isSignedIn);
        };

        $scope.checkSigninStatus = function (isSignedIn) {
            if (isSignedIn) {
                $scope.config.isValid = true;
                $scope.config.googleEmail = gapi.auth2.getAuthInstance().currentUser.get().getBasicProfile().getEmail();
            } else {
                $scope.config.isValid = false;

                Promise.resolve(gapi.auth2.getAuthInstance().signIn()).then(() => {

                    $scope.config.isValid = true;
                    $scope.config.googleEmail = gapi.auth2.getAuthInstance().currentUser.get().getBasicProfile().getEmail();

                    setInterval(function () { $scope.$apply(); }, 1);
                });
            }
        };

        $scope.signOut = function () {
            signOut();
            $scope.config.isValid = false;
            $scope.config.googleEmail = null;
        };

        $scope.validateEmail = function (email) {
            const re = /^(([^<>()\[\]\\.,;:\s@"]+(\.[^<>()\[\]\\.,;:\s@"]+)*)|(".+"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
            return re.test(String(email).toLowerCase());
        };

        $scope.loadConfig = function () {

            $scope.resource.integration = $("input:checked").val();

            if ($scope.resource.integration == '4') {
                return;
            }
            if ($scope.resource.integration == '3') {
                if (gapi.auth2.getAuthInstance().isSignedIn.get()) {
                    $scope.config.googleEmail = gapi.auth2.getAuthInstance().currentUser.get().getBasicProfile().getEmail();
                }
                return;
            }

            //$scope.config = {};

            $http({
                method: 'GET',
                url: `/web/unit/credenciales-api/${$scope.resource.integration}`
            }).then(function (result) {
                if ($scope.resource.integration == '4' || $scope.resource.integration == '3') return;
                $scope.config = result.data;
            }).catch(function () {
                if ($scope.resource.integration == '4' || $scope.resource.integration == '3') return;
                $scope.config = {
                    id: '',
                    email: '',
                    password: '',
                    isValid: false
                };
            });
        };

        $scope.showModalConfig = function () {
            $scope.showModal = true;
            $("#config-modal").modal("show");
        };

        $('#config-modal').on('hidden.bs.modal', function () {
            $scope.loadConfig();
            $scope.showModal = false;
        });

        $scope.validateConfig = function () {
            $scope.config.isValid = true;
            $scope.config.emailMessage = "";
            if ($scope.config.password == null || $scope.config.password == '') {
                $scope.config.isValid = false;
            }
            if ($scope.config.email == null || $scope.config.email == '') {
                $scope.config.isValid = false;
            }
            else if ($scope.validateEmail($scope.config.email) == false) {
                $scope.config.isValid = false;
                $scope.config.emailMessage = 'Formato de correo no válido.';
            }
            //else if (!$scope.config.email.includes(`@${$("#institution").val()}.edu.pe`) && !$scope.config.email.includes("@enchufate.pe")) {
            //    $scope.config.isValid = false;
            //    $scope.config.emailMessage = 'El correo no pertenece a la institución.';
            //}

            //if ($("#integration").val() == '3') {
            //    $scope.config.isValid = true;
            //}
        };

        $scope.saveConfig = function () {

            if ($scope.resource.integration == '3' || $scope.resource.integration == '4') {
                return;
            }

            $scope.config.integration = $scope.resource.integration;

            $http({
                method: 'POST',
                url: `/web/unit/credenciales-api/${$scope.resource.integration}`,
                data: _app.functions.toFormData($scope.config),
                headers: { 'Content-Type': undefined }
            }).then(function (result) {
                _app.functions.alert('success', result.data.title, result.data.text);
                $scope.validateResource();
                $scope.loadUnits();
                $("#config-modal").modal("hide");
            }).catch(function (result) {
                _app.functions.alert('error', result.title, result.text);
            });
        };
    }

    //google calendar
    {
        $scope.addEvent = function () {

            var start = $("#start").data("DateTimePicker").date()._d;
            var end = new Date(start.getTime() + $scope.resource.minutes * 60000);

            var parameters = {
                'summary': $scope.resource.name,
                'description': $scope.resource.description,
                'start': {
                    'dateTime': start,
                    'timeZone': 'America/Lima'
                },
                'end': {
                    'dateTime': end,
                    'timeZone': 'America/Lima'
                },
                'conferenceData': {
                    'createRequest': {
                        'requestId': 'someRandomKey'
                    }
                },
                'recurrence': [],
                'attendees': [],
                'reminders': {
                    'useDefault': false,
                    'overrides': [
                        { 'method': 'email', 'minutes': 24 * 60 },
                        { 'method': 'popup', 'minutes': 10 }
                    ]
                }
            };

            var request = gapi.client.calendar.events.insert({
                'calendarId': 'primary',
                'resource': parameters,
                'conferenceDataVersion': 1,
                'sendNotifications': true
            });

            request.execute(function (event) {
                $scope.resource.googleId = event.id;
                $scope.resource.hangout = event.hangoutLink;

                $http({
                    method: 'POST',
                    url: `/web/unit/recursos/guardar`,
                    data: _app.functions.toFormData($scope.resource),
                    headers: { 'Content-Type': undefined }
                }).then(function (result) {
                    swal({
                        title: result.data.title,
                        text: result.data.text,
                        type: "success",
                        showCancelButton: false,
                        confirmButtonColor: "#66BB6A",
                        confirmButtonText: "Ok",
                        closeOnConfirm: false
                    }, function () {
                        if ($scope.resource.activity != 'unit' || $scope.resource.activity != 'class')
                            window.location.href = result.data.url;
                    });
                }).catch(function (result) {
                    swal({
                        title: result.data.title,
                        text: result.data.text,
                        type: "error",
                        showCancelButton: false,
                        confirmButtonColor: "#EF5350",
                        confirmButtonText: "Ok",
                        closeOnConfirm: false
                    }, function () {
                        location.reload();
                    });
                }).finally(function () {
                    $scope.view = 0;
                    $(".course-container input").attr("disabled", false);
                    $(".course-container button").attr("disabled", false);
                    $scope.hideLoader();
                });
            });
        };

        $scope.removeEvent = function (id) {

            var request = gapi.client.calendar.events.delete({
                'calendarId': 'primary',
                'eventId': id
            });

            request.execute();
        };
    }

    //vcs
    {
        $scope.addRecording = function () {
            $("#recording-modal").modal("show");
        };

        $scope.saveRecording = function () {

            $("#recording-modal input,select,button").attr("disabled", true);

            $http({
                method: 'POST',
                url: `/web/unit/clases-virtuales/grabaciones/guardar`,
                data: _app.functions.toFormData($scope.recording),
                headers: { 'Content-Type': undefined }
            }).then(function (result) {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: "success",
                    showCancelButton: false,
                    confirmButtonColor: "#66BB6A",
                    confirmButtonText: "Ok",
                    closeOnConfirm: true
                }, function () {
                    $scope.recording = {};
                    $scope.getVirtualClasses();
                    $("#recording-modal").modal("hide");
                });
            }).catch(function (result) {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: "error",
                    showCancelButton: false,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: "Ok",
                    closeOnConfirm: false
                });
            }).finally(function () {
                $("#recording-modal input,select,button").attr("disabled", false);
            });
        };

        $scope.loadClasses = function () {
            $http({
                method: 'GET',
                url: `/web/unit/clases/get`,
                params: { s: $scope.sectionId }
            }).then(function (result) {
                //$scope.classes = result;
                $scope.classes = [];
            }).catch(function () {
                $scope.classes = [];
            });
        };

        $scope.selectClass = function () {

            var item = $scope.classes.find(x => x.id == $scope.resource.classId);

            $scope.resource.minutes = item.minutes;
            $scope.resource.start = item.dateString;

            $("#start").data("DateTimePicker").date(new Date(item.date).toLocaleDateString());
        };

        $scope.validateRecording = function () {

            $scope.recording.isValid = true;

            if ($scope.recording.virtualClassId == null || $scope.recording.virtualClassId == '') {
                $scope.recording.isValid = false;
            }
            if ($scope.recording.name == null || $scope.recording.name == '') {
                $scope.recording.isValid = false;
            }
            if ($scope.recording.url == null || $scope.recording.url == '') {
                $scope.recording.isValid = false;
            }
            if ($scope.recording.url != null && $scope.recording.url != '') {
                if (!$scope.recording.url.includes('https://') && !$scope.recording.url.includes('http://') && !$scope.recording.url.includes('meet')) {
                    $scope.recording.isValid = false;
                }
            }
        };

        $scope.getVirtualClasses = function () {
            $scope.recording = {};
            $scope.recording.isValid = false;

            $http({
                method: 'GET',
                url: `/web/unit/clases-virtuales/get`,
                params: { s: $scope.sectionId }
            }).then(function (result) {
                $scope.vcs = result.data;
            }).catch(function () {
                $scope.vcs = [];
            });
        };

        $scope.deleteRecording = function (id, title, message, button) {
            swal({
                title: title,
                text: message,
                type: "warning",
                showCancelButton: true,
                confirmButtonColor: "#DD6B55",
                confirmButtonText: button,
                closeOnConfirm: true
            }, function (isconfirm) {
                if (isconfirm) {
                    $http({
                        method: 'POST',
                        url: `/web/unit/clases-virtuales/grabaciones/eliminar/${id}`,
                    }).then(function (result) {
                        swal({
                            title: result.data.title,
                            text: result.data.message,
                            type: "success",
                            showCancelButton: false,
                            confirmButtonColor: "#66BB6A",
                            confirmButtonText: "Ok",
                            cancelButtonText: result.data.cancel,
                            closeOnConfirm: false
                        });
                        $scope.getVirtualClasses();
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

        $scope.toggleVcs = function (vc) {
            vc.show = vc.show == true ? false : true;
        };

        $scope.detailRecording = function (recording) {
            window.open(recording.url, '_blank');
        };
    }

    //import

    $scope.loadResources = function () {
        $("#import-resources").modal("show");
    };

    $http.get("/web/evaluations/periodos", {
    }).then(function (result) {
        $scope.terms = result.data;
    }).catch(function (result) {
        $scope.terms = [];
    });

    $scope.updateSections = function () {
        $http.get("/web/evaluations/buscar-examenes/secciones/get", {
            params: {
                "termId": $scope.termId
            }
        }).then(function (result) {
            $scope.sections = result.data;
        }).catch(function (result) {
            $scope.sections = [];
        });
    };

    $scope.importResources = [];
    $scope.importContentId = "";

    $scope.searchResources = function () {
        $http.get("/web/unit/recursos/buscar", {
            params: {
                "sectionId": $scope.sectionId2
            }
        }).then(function (result) {
            $scope.importUnits = result.data;
            $scope.importResources = [];

        }).catch(function (result) {
            $scope.importUnits = [];
            $scope.importResources = [];
        });
    };

    $scope.import = function () {

        var data = {
            "Resources": $scope.importResources,
            "ContentId": $scope.importContentId
        };

        $http({
            method: 'POST',
            url: '/web/unit/importar-recursos',
            data: _app.functions.toFormData(data),
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            _app.functions.alert('success', 'Completado', 'Se importaron los recursos');
            $scope.loadUnits();
        }).catch(function (result) {
            _app.functions.alert('error', 'Error', 'Ocurrió un error.');
        });
    };

    $scope.isSelected = function (resource) {
        let index = $scope.importResources.find(x => x.id === resource.id);
        return index != undefined;
    };

    $scope.selectResource2 = function (resource) {
        let index = -1;

        for (var i = 0; i < $scope.importResources.length; i += 1) {
            if ($scope.importResources[i].id === resource.id) {
                index = i;
            }
        }

        if (index > -1) {
            $scope.importResources.splice(index, 1);
        }
        else {
            $scope.importResources.push({
                id: resource.id,
                activity: resource.activity
            });
        }
    };

    $scope.selectContent = function (content) {
        $scope.importContentId = content.id;
    };

    //

    $scope.toggle = function (content) {
        if (content.show == false) {
            $http({
                method: 'GET',
                url: `/web/unit/contenidos/${content.id}`
            }).then(function (result) {
                content.activities = result.data;
            }).catch(function () {
                content.activities = [];
            });
        }
        content.show = content.show == true ? false : true;
    };

    $scope.view = 0;

    $scope.sectionId = readParameters.get('s');

    $scope.units = [];

    $scope.unitId = null;

    $scope.resource = {};

    $scope.recording = {};

    $scope.config = {};

    $scope.loadUnits();

    $scope.loadConfig();

    //$scope.getVirtualClasses();

    //$scope.loadClasses();
});