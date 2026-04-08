app.controller('UserManage', function (readParameters, $scope, $http) {

    $http.get("/Manager/ListUsers").then(function (result) {
        $scope.Users = result.data;
    }).catch(function () {
    });

});

app.controller('ManualManage', function (readParameters, $scope, $http) {

    $scope.ManualId = readParameters.get("ManualId");

    $http.get("/web/Manual/ListManualAdmin").then(function (result) {
        $scope.Manuals = result.data;
    }).catch(function () {
    });

});