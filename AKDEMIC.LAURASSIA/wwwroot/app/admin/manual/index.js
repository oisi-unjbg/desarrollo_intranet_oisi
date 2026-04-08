app.controller('index', function ($scope, $http) {

    $scope.form = {
        title: '',
        content: '',
        type: '0',
        URL: null,
        available: true
    };

    $scope.invalid = true;

    $('#URL').bind('change', function () {
        if (this.files.length > 0) {
            if (this.files[0].size / 1000000 > 20) {
                $("#URL").val("");
                $('#blah').html("");
                swal({
                    title: $(this).data('title'),
                    text: $(this).data('subtitle'),
                    type: "warning",
                    showCancelButton: false,
                    confirmButtonColor: "#DD6B55",
                    confirmButtonText: $(this).data('answer'),
                    closeOnConfirm: false,
                    showLoaderOnConfirm: true
                });
            }
            else {
                $scope.form.URL = this.files[0];
                $('#blah').html($("#URL").val());
            }
            $scope.validate();
            $scope.$apply();
        }
    });

    $('#add').on('hidden.bs.modal', function () {
        $scope.form.title = '';
        $scope.form.content = '';
        $scope.form.type = 0;
        $scope.form.URL = null;
        $scope.form.available = true;
        $scope.$apply();
    });

    $scope.validate = function () {
        $scope.invalid = false;
        if ($scope.form.title === undefined || $scope.form.title.length === 0)
            $scope.invalid = true;
        if ($scope.form.content === undefined || $scope.form.content.length === 0)
            $scope.invalid = true;
        if ($("#URL").val() === "")
            $scope.invalid = true;
        if ($scope.form.type === 0)
            $scope.invalid = true;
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
            url: '/manual/agregar',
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