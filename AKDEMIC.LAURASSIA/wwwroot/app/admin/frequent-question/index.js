app.controller('index', function ($scope, $http) {
    $scope.form = {
        title: '',
        description: '',
        state: true,
        links: [],
    };

    $scope.invalid = true;

    $('#add').on('hidden.bs.modal', function () {
        $scope.form.title = '';
        $scope.form.description = '';
        $scope.form.state = true;
        $scope.form.links = [];
        $scope.invalid = true;
        $scope.$apply();
    });
    $scope.DeleteUrl= function (index) {
        $scope.form.links.splice(index, 1);
    };
    $scope.validate = function () {
        $scope.invalid = false;
        if ($scope.form.title === undefined || $scope.form.title.length === 0)
            $scope.invalid = true;
        if ($scope.form.description === undefined || $scope.form.description.length === 0)
            $scope.invalid = true;

        for (var i = 0; i < $scope.form.links.length; i++) {
            if ($scope.form.links[i].url === undefined || $scope.form.links[i].url.length === 0) {
                $scope.invalid = true;
                break;
            }
        }
    };
    $scope.AddLink= function () {
        $scope.form.links.push({ "id": "", "url": "" });
    };
    $scope.loader = function (status) {
        if (!status) {
            $("#loader").hide();
            return;
        }

        var loader = document.getElementById("loader");
        loader.style.height = loader.parentNode.getBoundingClientRect().height + "px";
        loader.style.width = loader.parentNode.getBoundingClientRect().width + "px";
        loader.style.marginTop = "-" + loader.parentNode.getBoundingClientRect().height + "px";
        loader.style.display = "block";
    };

    $scope.submit = function () {
        $scope.loader(true);
        $http({
            method: 'POST',
            url: '/web/frequentQuestion/agregar',
            data: _app.functions.toFormData($scope.form),
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            $('#add').modal('hide');
            _app.functions.alert('success', result.data.title, result.data.text, result.data.url);
        }).catch(function (result) {
            _app.functions.alert('error', result.data.title, result.data.text, result.data.url);
        }).finally(function () {
            $scope.loader(false);
        });
    };
});