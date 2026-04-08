app.controller('index', function ($scope, $http) {

    $scope.form = {
        title: '',
        content: '',
        dateBegin: '',
        dateEnd: '',
        type: '0',
        status: true
    };

    $scope.invalid = true;

    //datetimepicker
    (function ($) {
        $('.datepicker').datetimepicker(_app.constants.datetimepicker);
        $('.datepicker').click(function () {
            var input = $('.datepicker');
            input.trigger('input');
            input.trigger('change');
        });

        $("#dateBegin").on("dp.change", function (e) {
            $('#dateEnd').data("DateTimePicker").minDate($('#dateBegin').data("DateTimePicker").date());
            if ($(e.target).val() === '') {
                $("#dateBegin").val(e.oldDate._i);
                $('#dateBegin').datetimepicker('hide');
            }
            else {
                $scope.form.dateBegin = $(e.target).val();
                $scope.$apply();
                $scope.validate();
            }
            $scope.$apply();
        });
        $("#dateEnd").on("dp.change", function (e) {
            $('#dateBegin').data("DateTimePicker").maxDate($('#dateEnd').data("DateTimePicker").date());
            if ($(e.target).val() === '') {
                $("#dateEnd").val(e.oldDate._i);
                $('#dateEnd').datetimepicker('hide');
            }
            else {
                $scope.form.dateEnd = $(e.target).val();
                $scope.$apply();
                $scope.validate();
            }
            $scope.$apply();
        });
    })(jQuery);

    $('#add').on('hidden.bs.modal', function () {
        $scope.form.title = '';
        $scope.form.content = '';
        $scope.form.dateBegin = '';
        $scope.form.dateEnd = '';
        $scope.form.type = 0;
        $scope.form.status = true;
        $scope.invalid = true;
        $scope.$apply();
    });

    $scope.validate = function () {
        $scope.invalid = false;
        if ($scope.form.title === undefined || $scope.form.title.length === 0)
            $scope.invalid = true;
        if ($scope.form.content === undefined || $scope.form.content.length === 0)
            $scope.invalid = true;
        if ($scope.form.dateBegin === undefined || $scope.form.dateBegin.length === 0)
            $scope.invalid = true;
        if ($scope.form.dateEnd === undefined || $scope.form.dateEnd.length === 0)
            $scope.invalid = true;
        if ($scope.form.type == 0)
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
        $scope.form.state = $scope.form.status;
        $http({
            method: 'POST',
            url: '/generalAnnouncement/agregar',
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