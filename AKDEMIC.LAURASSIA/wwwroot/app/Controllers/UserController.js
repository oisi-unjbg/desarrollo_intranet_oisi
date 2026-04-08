app.controller('UserController', function ($scope, $http) {
    $scope.list = function (userId) {
        $http.get("/web/user/section", {
            params: { "userId": userId }
        }).then(function (result) {
            if (result.data === "")
                result.data = [];
            $('#sections-list').modal();
            $scope.listsections = result.data;
            $scope.$apply;
        }).catch(function (result) {
            $scope.listsections = [];
        });
    };
});