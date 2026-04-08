connection.on("NewForum", function (TName, Text, Where, Picture, Url) {
    shoNotificationNewForum(TName, Text, Where, Picture, Url);
});