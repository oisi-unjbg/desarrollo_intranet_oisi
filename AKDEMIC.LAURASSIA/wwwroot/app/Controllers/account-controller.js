app.controller('login', function ($scope, $http) {

    var functions = {
        toggle: {
            init: function () {
                $scope.show = false;

                $("#m_login_signin_submit").click(function () {
                    functions.account.login();
                });
            }
        },
        locked: {
            init: function () {
                let isLockedOut = $("#IsLockedOut").val();
                if (isLockedOut == 1) {
                    swal({
                        title: 'Su usuario ha sido bloqueado',
                        text: `${$('#Reason').val()}`
                    });
                }
            }
        },
        account: {
            init: function () {
                $scope.message = "";
            },
            login: function () {

                $(".form input,button").attr("disabled", true);

                $scope.account = {
                    username: $scope.username,
                    password: $scope.password
                };

                $http({
                    method: 'POST',
                    url: `/account/login${window.location.search}`,
                    data: _app.functions.toFormData($scope.account),
                    headers: { 'Content-Type': undefined }
                }).then(function (result) {
                    if (result.data.status == true) {
                        window.location.href = result.data.data;
                    }
                    else {
                        $(".form input,button").attr("disabled", false);
                        $scope.message = result.data.data;
                        if (result.data.detail != null) {
                            swal({
                                title: 'Su usuario ha sido bloqueado',
                                text: `${result.data.detail}`
                            });
                        }
                    }
                }).catch(function (result) {
                    $(".form input,button").attr("disabled", false);
                    $scope.message = result;
                }).finally(function () {
                });
            }
        },
        init: function () {
            this.toggle.init();
            this.account.init();
            this.locked.init();
        }
    };

    functions.init();

    $scope.swap = function () {
        $scope.show = !$scope.show;
        var x = $(".group")[1].children[0];
        x.type === "password" ? x.type = "text" : x.type = "password";
    };
}); 