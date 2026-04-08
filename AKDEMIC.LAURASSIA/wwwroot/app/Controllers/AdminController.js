app.controller('ActivityController', function ($scope, $http) {
    $http({
        method: 'GET',
        url: `/web/useractivity/list`,
        headers: { 'Content-Type': undefined }
    }).then(function (result) {
        $scope.listUserActivity = result.data;
    }).catch(function (result) {
        $scope.listUserActivity = [];
    });
}); 