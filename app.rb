# frozen_string_literal: true

module Palworld
  BUILD = '8np4-35073e'
  SCORES = { "core" => 1, "utils" => 6, "misc" => 7 }.freeze

  def self.hot
    SCORES.select { |_key, value| value >= 5 }.keys.sort
  end
end

puts Palworld::BUILD if $PROGRAM_NAME == __FILE__
# 9xyy-3f28
