var app = angular.module('App', ['ngSanitize', 'ngMessages']);
var system = "Login";

var connection = new signalR.HubConnectionBuilder().withUrl("/hubs/laurassia").build();

toastr.options = {
    closeButton: true,
    positionClass: "toast-top-right",
    preventDuplicates: true,
    showDuration: "3000",
    hideDuration: "10000",
    progressBar: true,
    showEasing: "swing",
    hideEasing: "linear",
    showMethod: "fadeIn",
    hideMethod: "fadeOut"
};

app.factory("readParameters", function () {
    return {
        get: function (name) {
            var result = null,
                tmp = [];
            location.search
                .substr(1)
                .split("&")
                .forEach(function (item) {
                    tmp = item.split("=");
                    if (tmp[0] === name) result = decodeURIComponent(tmp[1]);
                });
            return result;
        }
    };
});

app.directive('lrBindFile', function () {
    return {
        restrict: 'A',
        link: function (scope, elem, attrs) {
            elem.bind('change', function (event) {
                var files = event.target.files;
                var file = files[0];
                scope[attrs.ngModel] = file ? file : undefined;
                scope.$apply();
            });

            elem.bind('dropify.afterClear', function (event) {
                var files = event.target.files;
                var file = files[0];
                scope[attrs.ngModel] = file ? file : undefined;
            });


        }
    };
});

app.directive('lrEnterSubmit', function () {
    return {
        restrict: 'A',
        link: function (scope, elem, attrs) {

            elem.bind('keydown', function (event) {
                var code = event.keyCode || event.which;

                if (code === 13) {
                    if (!event.shiftKey) {
                        event.preventDefault();
                        scope.$apply(attrs.lrEnterSubmit);
                    }
                }
            });
        }
    };
});

app.directive('lrScrollt', function () {
    return {
        restrict: 'A',
        link: function (scope, elem, attrs) {
            elem.scroll(function () {
                if (elem.scrollTop() === 0 && scope.$eval(attrs.lrScrollt)) {
                    scope.GetOtherMsg();
                }
            });
        }
    };
});

app.directive('lrSubmitting', function () {
    return {
        restrict: 'A',
        link: function (scope, elem, attrs) {
            var oldLabel = elem.text();
            scope.completedLabel;

            elem.bind('click', function (event) {
                scope.wasSubmitted = true;
                if (!scope.isSubmitting && scope.$eval(attrs.lrSubmittingExp)) {
                    scope.isSubmitting = true;
                    scope.$eval(attrs.lrSubmitting);
                }
            });

            scope.$watch('isSubmitting', function (nval, oval) {
                if (nval === true) {
                    elem.addClass('lr-button-submitting').removeClass('btn-def');
                    elem.attr('disabled', true);
                    elem.text(scope.savinglabel);
                }
                else if (nval === false && nval !== oval) {
                    elem.addClass('btn-def').removeClass('lr-button-submitting');
                    elem.attr('disabled', false);
                    elem.text(oldLabel);
                }
            });
        }
    };
});

app.filter('removeHTMLTags', function () {
    return function (text) {
        return text ? String(text).replace(/<[^>]+>/gm, '').replace(/&nbsp;/g, '') : '';
    };
});

app.controller('MainCtrl', function (readParameters, $scope, $http) {
    $scope.isSubmitting = false;
    $scope.wasSubmitted = false;
    $scope.SectionId = readParameters.get("s") || null;
    $scope.Name = "";

    $http({
        method: 'GET',
        url: `/web/user/info/data`,
        headers: { 'Content-Type': undefined }
    }).then(function (result) {
        $scope.User = result.data;
        if ($scope.User.picture != null) $scope.User.picture = $scope.User.picture.replaceAll('\\', '/');
    }).catch(function (result) {
        $scope.User = [];
    });

    $scope.library = function () {
        var url = "";

        $http({
            method: 'GET',
            url: `/web/user/biblioteca`,
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            if (result.data != null) {
                url = `https://www.ebooks7-24.com/?e=${result.data.dni}&n=${result.data.name}&l=${result.data.lastname}&email=${result.data.email}&escuela=${result.data.career}&facultad=${result.data.faculty}`;
                url = url.replaceAll(" ", "%20");
                window.open(url, '_blank');
            }
        }).catch(function (result) {
        });
    };

    $scope.library2 = function () {
        var url2 = "";

        $http({
            method: 'GET',
            url: `/web/user/biblioteca`,
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            if (result.data != null) {
                url2 = `https://unsm-medicina.microsite-ebooks724.com/?e=${result.data.dni}&n=${result.data.name}&l=${result.data.lastname}&email=${result.data.email}&escuela=${result.data.career}&facultad=${result.data.faculty}`;
                url2 = url2.replaceAll(" ", "%20");
                window.open(url2, '_blank');
            }
        }).catch(function (result) {
        });
    };

    $scope.library3 = function () {
        var url3 = "";

        $http({
            method: 'GET',
            url: `/web/user/biblioteca`,
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            if (result.data != null) {
                url3 = `https://unsm-medicina.microsite-ebooks724.com/?e=${result.data.dni}&n=${result.data.name}&l=${result.data.lastname}&email=${result.data.email}&departamento=${result.data.career}&facultad=${result.data.faculty}`;
                url3 = url3.replaceAll(" ", "%20");
                window.open(url3, '_blank');
            }
        }).catch(function (result) {
        });
    };

    $http({
        method: 'GET',
        url: `/periodos-academicos/disponibles/get`,
        headers: { 'Content-Type': undefined }
    }).then(function (result) {
        $scope.terms = result.data;
    }).catch(function (result) {
        $scope.terms = [];
    });

    $scope.changeTerm = function (id) {
        $http({
            method: 'GET',
            url: `/periodos-academicos/disponibles/set/${id}`,
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            location.href = location.origin
        }).catch(function (result) {
            location.href = location.origin
        });
    };

    if ($scope.SectionId !== null) {
        $http({
            method: 'GET',
            url: `/web/section/get`,
            params: { s: $scope.SectionId },
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            $scope.Section = result.data;
            if (result.data.banner != null) {
                var url = `../../../../archivos/${result.data.banner}`.replaceAll('\\', '/');
                $scope.bannerStyle = `.page-content{ background: linear-gradient(to bottom, rgba(255,255,255,0) -75%, rgba(255,255,255,1) 20%), url(${url}) }`;
            }
        }).catch(function (result) {
            $scope.Section = "";
        });
    }

    connection.on("UserConnected", function (id) {
    });
    connection.on("UserDisconnected", function (id) {
    });
    connection.start().then(function () {
    }).catch(function (err) {
    });

    var idleTime = 0;
    var active = true;
    $(document).ready(function () {
    });
});

app.controller('AdminCtrl', function ($scope, $http) {
    $scope.Name = "";

    $http({
        method: 'GET',
        url: `/web/user/info/data`,
        headers: { 'Content-Type': undefined }
    }).then(function (result) {
        $scope.User = result.data;
    }).catch(function (result) {
        $scope.User = null;
    });

    connection.on("UserConnected", function (id) {
    });
    connection.on("UserDisconnected", function (id) {
    });
    connection.start().then(function () {
    }).catch(function (err) {
    });
});

app.controller('IndexController', function ($scope, $http) {

    //Listar todos los anuncios generales para alumnos y profesores
    $http({
        method: 'GET',
        url: `/web/SystemInfo/generalAnnouncements`,
        headers: { 'Content-Type': undefined }
    }).then(function (result) {
        $scope.listGeneralAnnouncement = result.data;
    }).catch(function (result) {
        $scope.listGeneralAnnouncement = [];
    });

    //Listar cursos del usuario por sistema

    $http({
        method: 'GET',
        url: `/web/user/info/system/courseinrole`,
        headers: { 'Content-Type': undefined }
    }).then(function (result) {
        $scope.listCourses = result.data;
    }).catch(function (result) {
        $scope.listCourses = [];
    });

    //Listar calendario del usuario

    $http({
        method: 'GET',
        url: `/web/calendar/list`,
        headers: { 'Content-Type': undefined }
    }).then(function (result) {
        $scope.listCalendar = result.data;
    }).catch(function (result) {
        $scope.listCalendar = [];
    });

    //Listar manuales del usuario
    $http({
        method: 'GET',
        url: `/web/SystemInfo/manuals`,
        headers: { 'Content-Type': undefined }
    }).then(function (result) {
        $scope.listManual = result.data;
    }).catch(function (result) {
        $scope.listManual = [];
    });
});

app.controller('QuickNavController', function ($scope, $http) {
    $http({
        method: 'GET',
        url: `/web/user/info/courseinrole`,
        headers: { 'Content-Type': undefined }
    }).then(function (result) {
        $scope.listCourses = result.data;
    }).catch(function (result) {
        $scope.listCourses = [];
    });
});

