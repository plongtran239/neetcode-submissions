class Solution {
    public int evalRPN(String[] tokens) {
        Stack<Integer> stack = new Stack<>();
        Map<String, Integer> operators = Map.of(
            "+", 1,
            "-", 2,
            "*", 3,
            "/", 4
        );

        for (String token : tokens) {
            if (operators.containsKey(token)) {
                int a = stack.pop();
                int b = stack.pop();
                switch (operators.get(token)) {
                    case 1 -> stack.push(b + a);
                    case 2 -> stack.push(b - a);
                    case 3 -> stack.push(b * a);
                    case 4 -> stack.push(b / a);
                }
            } else {
                stack.push(Integer.parseInt(token));
            }
        }

        return stack.pop();
    }
}
