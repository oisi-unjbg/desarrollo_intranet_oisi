app.controller('RepositoryController', function (readParameters, $scope, $http) {

    $scope.Search = "";
    $scope.activeLoading = "";
    $scope.PaperId = readParameters.get("PaperId");
    $scope.paperPage = 0;

    $scope.Redirect = function (Url, Parameter) {
        window.location.href = Url + "=" + Parameter + "&s=" + $scope.SectionId;
    };

    $scope.SearchPaper = function (pageRequest, bool) {
        if (bool == true) return;
        $scope.activeLoading = "true";
        $scope.listPaper = new Array();
        $.ajax({
            type: "POST",
            url: '/Web/repository/SearchPaper',
            data: {
                "Name": $("#papers").val(),
                "TopicId": $("#topic-search").val(),
                "CareerId": $("#career-search").val(),
                "AuthorId": $("#author-search").val(),
                "DateBegin": $("#db").val(),
                "DateEnd": $("#de").val(),
                "Page": $scope.paperPage + pageRequest
            },
            success: function (data) {
                $scope.listPaper = data;
                $scope.activeLoading = "";
                if (pageRequest === 0) {
                    $scope.paperPage = 0;
                } else {
                    $scope.paperPage = $scope.paperPage + pageRequest
                }
                $scope.$apply();
            },
            error: function () {
                $scope.listPaper = "";
                $scope.activeLoading = "";
            }
        });
    }

    $scope.Delete = function (Answer, SubTitle, Title, Id, Item) {
        var title = Title
        var subtitle = SubTitle
        var answer = Answer
        swal({
            title: title,
            text: subtitle,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: answer,
            closeOnConfirm: false
        }, function (isconfirm) {
            if (isconfirm) {
                $http.get("/web/repository/DeletePaper", {
                    params: { "PaperId": Id }
                }).then(function (result) {
                    if (result.data.type == "succes") {
                        swal({
                            title: result.data.title,
                            text: result.data.body,
                            type: "success",
                            showCancelButton: false,
                            confirmButtonColor: "#66BB6A",
                            confirmButtonText: "Ok",
                            closeOnConfirm: true
                        })

                        var index = $scope.listPaper.data.indexOf(Item);
                        $scope.listPaper.data.splice(index, 1);
                        $scope.$apply();
                    }
                    else {
                        swal({
                            title: result.data.title,
                            text: result.data.body,
                            type: "error",
                            showCancelButton: false,
                            confirmButtonColor: "#66BB6A",
                            confirmButtonText: "Ok",
                            closeOnConfirm: true
                        })
                    }
                }).catch(function (result) {
                    swal({
                        title: result.data.title,
                        text: result.data.body,
                        type: "error",
                        showCancelButton: false,
                        confirmButtonColor: "#66BB6A",
                        confirmButtonText: "Ok",
                        closeOnConfirm: true
                    })
                });
            }
        });
    }
});

app.controller('AddRepositoryController', function (readParameters, $scope, $http) {
    $scope.PaperId = "";
    $scope.Name = "";
    $scope.Year = 2017;
    $scope.URL = "";
    $scope.Authors = [];
    $scope.Topics = [];
    $scope.Careers = [];
    $scope.Edit = false;

    $scope.NameTouched = false;
    $scope.YearTouched = false;
    $scope.URLTouched = false;
    $scope.AuthorsTouched = false;
    $scope.TopicsTouched = false;
    $scope.CareersTouched = false;

    $scope.NameCompleted = function () {
        if ($scope.Name == "" || $scope.Name == undefined) {
            return false
        }
        return true;
    };

    $scope.YearCompleted = function () {
        if ($scope.Year == "" || $scope.URL == undefined) {
            return false
        }
        return true;
    };

    $scope.URLCompleted = function () {
        if ($scope.Edit) {
            return true;
        }
        if ($scope.URL == "" || $scope.URL == undefined) {
            return false
        }
        return true;
    };

    $scope.AuthorsCompleted = function () {
        if ($scope.Authors.length == 0) {
            return false;
        }
        return true;
    };

    $scope.TopicsCompleted = function () {
        if ($scope.Topics.length == 0) {
            return false;
        }
        return true;
    };

    $scope.CareersCompleted = function () {
        if ($scope.Careers.length == 0) {
            return false;
        }
        return true;
    };

    $scope.isfinished = function () {
        var v1 = $scope.NameCompleted();
        var v2 = $scope.URLCompleted();
        var v3 = $scope.AuthorsCompleted();
        var v4 = $scope.TopicsCompleted();
        var v5 = $scope.CareersCompleted();
        var v6 = $scope.YearCompleted();

        if (v1 && v2 && v3 && v4 && v5 && v6) {
            return true;
        }
        return false;
    };
});