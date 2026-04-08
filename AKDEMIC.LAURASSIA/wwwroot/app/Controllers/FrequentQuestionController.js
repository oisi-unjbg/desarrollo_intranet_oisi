var formatoAngularUsed = "DD/MM/YYYY HH:mm";
app.controller('AddFrequentQuestionController', function (readParameters, $scope, $http) {

    $scope.getformatDateBaseTodayAdd = function (m1, d1, y1, h1, m1) {
        function addZero(i) {
            if (i < 10) {
                i = "0" + i;
            }
            return i;
        }
        function myFunction(h1, m1) {
            var d = new Date();
            var h = addZero(d.getHours()) + h1;
            var m = addZero(d.getMinutes()) + m1;
            var s = addZero(d.getSeconds());
            return h + ":" + m;
        }
        function myfunction2(m1, d1, y1) {
            var today = new Date();
            var dd = today.getDate() + d1;
            var mm = today.getMonth() + 1 + m1; //January is 0!
            var yyyy = today.getFullYear() + y1;
            if (dd < 10) {
                dd = '0' + dd
            }
            if (mm < 10) {
                mm = '0' + mm
            }
            return mm + '/' + dd + '/' + yyyy;
        }
        return myfunction2(m1, d1, y1) + ' ' + myFunction(h1, m1);
    }
    $scope.GeneralAnnouncementId = "";
    $scope.Title = "";
    $scope.Content = "";
    $scope.Type = "";
    $scope.DateBegin = "";
    $scope.DateEnd = "";
    $scope.State = false;
    $scope.TitleTouched = false;
    $scope.ContentTouched = false;
    $scope.TypeTouched = false;
    $scope.StateTouched = false;
    $scope.resetData = function () {
        $scope.TitleTouched = false;
        $scope.ContentTouched = false;
        $scope.TypeTouched = false;
        $scope.StateTouched = false;
        $scope.GeneralAnnouncementId = "";
        $scope.Title = "";
        $scope.Content = "";
        $scope.Type = "";
        $scope.DateBegin = "";
        $scope.DateEnd = "";
        $scope.State = false;
    };
    $scope.setstate = function () {
        $scope.State = $scope.State ? false : true;
    }
    $scope.isovermaxorundermincharacters = function (data, min, max) {
        var contdata = data.split('').length;
        if (contdata > min || contdata < max) {
            return false;
        }
        return true;
    }
    $scope.pressTitle = function () {
        $scope.TitleTouched = true;
    }
    $scope.pressTitle = function () {
        $scope.ContentTouched = true;
    }
    $scope.pressType = function () {
        $scope.TypeTouched = true;
    }
    $scope.pressState = function () {
        $scope.StateTouched = true;
    }
    $scope.getstateTitle = function () {
        if ($scope.Title == undefined) {
            return false;
        }
        if ($scope.Title == '') {
            return false;
        }
        if ($scope.isovermaxorundermincharacters($scope.Title, 1, 75)) {
            return false;
        }
        return true;
    };
    $scope.getstateType = function () {
        if ($scope.Type == undefined) {
            return false;
        }
        if ($scope.Type == '') {
            return false;
        }
        return true;
    };
    $scope.getstateContent = function () {
        if ($scope.Content == undefined) {
            return false;
        }
        if ($scope.Content == '') {
            return false;
        }
        if ($scope.isovermaxorundermincharacters($scope.Content, 1, 500)) {
            return false;
        }
        return true;
    };
    $scope.stateType = function () {
        if ($scope.Type == undefined) {
            return false;
        }
        if ($scope.Type == '') {
            return false;
        }
        return true;
    }
    $scope.addAnnouncementSate = function () {
        var v2 = $scope.getstateTitle();
        var v4 = $('#Description').val() != "";
        if (v2 && v4)
            return true;
        if ($scope.validate())
            return true;
        return false;
    }

    $scope.insertEvent = function (event) {
        var request = gapi.client.calendar.events.insert({
            'calendarId': 'primary',
            'resource': event
        });
        request.execute(function (event) {
            appendPre('Event created: ' + event.htmlLink);
        });
    }
    $scope.AddLink = function () {
        $scope.Links.push({ "id": "", "url": "" });
    };
    $scope.GetFrequentQuestionLinks = function (id) {
        $http.get("/web/FrequentQuestion/GetLinks?FrequentQuestionId=" + id).then(function (result) {
            $scope.Links = result.data;
        }).catch(function (result) {
        });
    };
    $scope.FequentQuestionId = "";
    $scope.Links = [];
    $scope.DeleteUrl = function (index) {
        $scope.Links.splice(index, 1);
    };
    $scope.validate = function () {
        $scope.invalid = false;
        for (var i = 0; i < $scope.Links.length; i++) {
            if ($scope.Links[i].url === undefined || $scope.Links[i].url.length === 0) {
                $scope.invalid = true;
                break;
            }
        }
    };
})