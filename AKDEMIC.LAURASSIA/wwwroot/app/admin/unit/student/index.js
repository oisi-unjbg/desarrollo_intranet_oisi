app.controller('Index', function (readParameters, $scope, $http) {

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
        }).catch(function () {
            $scope.units = [];
        });
    };

    //resource
    {
        $scope.class = function (resource) {
            if (resource.activity != 'unit')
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
                window.location.href = `/web/evaluations/ListAllTests?s=${resource.sectionId}`;
            else if (resource.activity == 'forum')
                window.location.href = `/web/forum/details?f=${resource.id}&s=${resource.sectionId}`;
            else if (resource.activity == 'homework')
                window.location.href = `/web/homework/upload?h=${resource.id}&s=${resource.sectionId}`;
            else if (resource.activity == 'class')
                window.location.href = `/web/conference?s=${resource.sectionId}`;
            else if (resource.activity == 'reading')
                window.open(`/web/reading/archivo/${resource.id}`, '_blank');
            else {
                if (resource.type == 1) {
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

    //vcs
    {
        $scope.getVirtualClasses = function () {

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

        $scope.toggleVcs = function (vc) {
            vc.show = vc.show == true ? false : true;
        };

        $scope.detailRecording = function (recording) {
            window.open(recording.url, '_blank');
        };
    }

    $scope.view = 0;

    $scope.sectionId = readParameters.get('s');

    $scope.units = [];

    $scope.unitId = null;

    $scope.loadUnits();

    $scope.getVirtualClasses();
});