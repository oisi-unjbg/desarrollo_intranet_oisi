app.controller('WikiController', function ($scope, $http) {

    $http.get("/web/wiki/list", {
        params: { s: $scope.SectionId, }
    }).then(function (result) {
        $scope.listWikis = result.data;
    }).catch(function (result) {
        $scope.listWikis = []
    });

    $scope.delete = function (w, title, subtitle, answer) {
        swal({
            title: title,
            text: subtitle,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: answer,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isconfirm) {
            if (isconfirm) {
                $http.get("/web/wiki/delete", {
                    params: { w: w }
                }).then(function (result) {
                    location.reload();
                }).catch(function (result) {
                });
            }
        });
    };
})

app.controller('AddEditWikiController', function (readParameters, $scope, $http) {
    $scope.WikiId = readParameters.get("w") || null;
})